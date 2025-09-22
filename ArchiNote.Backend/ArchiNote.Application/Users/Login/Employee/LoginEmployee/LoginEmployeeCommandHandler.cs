using ArchiNote.Application.Abstractions.Authentication;
using ArchiNote.Application.Abstractions.Data;
using ArchiNote.Application.Abstractions.Handlers;
using ArchiNote.Application.Abstractions.Messaging;
using ArchiNote.Domain.OrganizationUsers;
using ArchiNote.Domain.Users;
using ArchiNote.SharedKernel;
using Microsoft.EntityFrameworkCore;

namespace ArchiNote.Application.Users.Login.Employee.LoginEmployee;

public sealed class LoginEmployeeCommandHandler(IApplicationDbContext dbContext, IPasswordManager passwordManager, ITokenProvider tokenProvider) 
    : BaseCommandHandler(dbContext), 
        ICommandHandler<LoginEmployeeCommand,  LoginEmployeeResult>
{
    public async Task<Result<LoginEmployeeResult>> Handle(LoginEmployeeCommand command,
        CancellationToken cancellationToken)
    {
        var user = await dbContext.Users
            .AsNoTracking()
            .Include(ou => ou.OrganizationUsers)
            .ThenInclude(o => o.Organization)
            .SingleOrDefaultAsync(u => u.Email == command.Email && u.IsActive, cancellationToken);

        if (user is null)
        {
            return Result.Failure<LoginEmployeeResult>(UserErrors.InvalidEmailOrPassword);
        }

        var verified = passwordManager.VerifyPassword(user.PasswordHash, command.Password);

        if (!verified)
        {
            return Result.Failure<LoginEmployeeResult>(UserErrors.InvalidEmailOrPassword);
        }

        var employeeOrganizations = user.OrganizationUsers
            .Where(ou => (ou.Role is Role.OrganizationAdmin or Role.Employee or Role.ProjectManager) 
                         && ou.IsActive)
            .ToList();

        if (!employeeOrganizations.Any())
        {
            return Result.Failure<LoginEmployeeResult>(UserErrors.NoEmployeeAccess);
        }

        var availableOrganizations = employeeOrganizations
            .Where(ou => ou.Organization.IsActive)
            .Select(ou => new AvailableOrganization
            {
                Id = ou.Organization.Id,
                FullName = ou.Organization.FullName,
                Shortcut = ou.Organization.ShortName
            })
            .ToList();

        string token;
        bool requiresSelection;
        
        if (availableOrganizations.Count == 1)
        {
            var orgId = availableOrganizations.First().Id;
            token = tokenProvider.Create(user, orgId);
            requiresSelection =  false;
        }
        else
        {
            token = tokenProvider.CreateTemporary(user);
            requiresSelection =  true;
        }

        return Result.Success(new LoginEmployeeResult
        {
            Token = token,
            AvailableOrganizations = availableOrganizations,
            RequiresOrganizationSelection = requiresSelection
        });
    }
}