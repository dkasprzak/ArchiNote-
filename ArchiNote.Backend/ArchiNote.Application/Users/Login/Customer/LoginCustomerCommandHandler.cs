using ArchiNote.Application.Abstractions.Authentication;
using ArchiNote.Application.Abstractions.Data;
using ArchiNote.Application.Abstractions.Handlers;
using ArchiNote.Application.Abstractions.Messaging;
using ArchiNote.Domain.OrganizationUsers;
using ArchiNote.Domain.Users;
using ArchiNote.SharedKernel;
using Microsoft.EntityFrameworkCore;

namespace ArchiNote.Application.Users.Login.Customer;

internal sealed class LoginCustomerCommandHandler(IApplicationDbContext dbContext, IPasswordManager passwordManager, ITokenProvider tokenProvider)
    : BaseCommandHandler(dbContext), ICommandHandler<LoginCustomerCommand, string>
{
    public async Task<Result<string>> Handle(LoginCustomerCommand command, CancellationToken cancellationToken)
    {
        var user = await dbContext.Users
            .AsNoTracking()
            .Include(ou => ou.OrganizationUsers)
            .SingleOrDefaultAsync(x => x.Email == command.Email, cancellationToken);
        
        if (user is null)
        {
            return Result.Failure<string>(UserErrors.InvalidEmailOrPassword);
        }

        var verified = passwordManager.VerifyPassword(user.PasswordHash, command.Password);

        if (!verified)
        {
            return Result.Failure<string>(UserErrors.InvalidEmailOrPassword);
        }
        
        var customerOrganizations = user.OrganizationUsers
            .Where(ou => ou.Role == Role.Customer)
            .ToList();

        if (customerOrganizations.Count == 0)
        {
            return Result.Failure<string>(UserErrors.NoCustomerAccess);
        }
        
        var token = tokenProvider.Create(user);

        return token;
    }
}