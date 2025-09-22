using System.Linq.Expressions;
using ArchiNote.Application.Abstractions.Authentication;
using ArchiNote.Application.Abstractions.Data;
using ArchiNote.Application.Users.Login.Employee.LoginEmployee;
using ArchiNote.Domain.Organizations;
using ArchiNote.Domain.OrganizationUsers;
using ArchiNote.Domain.Users;
using ArchiNote.Infrastructure.Database;
using ArchiNote.UnitTests.Utils.Builders;
using Microsoft.EntityFrameworkCore;
using NSubstitute;
using Shouldly;
using Xunit.Abstractions;

namespace ArchiNote.UnitTests.Users.Login.Employee;

public class LoginEmployeeCommandHandlerTests
{
    private readonly ITestOutputHelper _testOutputHelper;
    private readonly ApplicationDbContext _dbContext;
    private readonly IPasswordManager _mockPasswordManager;
    private readonly ITokenProvider _mockTokenProvider;
    
    public LoginEmployeeCommandHandlerTests(ITestOutputHelper testOutputHelper)
    {
        _testOutputHelper = testOutputHelper;
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
            
        _dbContext = new ApplicationDbContext(options);
        _mockPasswordManager = Substitute.For<IPasswordManager>();
        _mockTokenProvider = Substitute.For<ITokenProvider>();
    }

    [Fact]
    public async Task Handle_UserNotFound_ReturnsFailure()
    {
        // Arrange
        var handler = CreateHandler();
        var command = new LoginEmployeeCommand("nonexistent@test.com", "password");
        
        // Act
        var result = await handler.Handle(command, CancellationToken.None);
        
        // Assert
        result.IsFailure.ShouldBeTrue();
        result.Error.ShouldBe(UserErrors.InvalidEmailOrPassword);
    }

    [Fact]
    public async Task Handle_UserInactive_ReturnsFailure()
    {
        // Arrange
        var inactiveUser = new UserTestBuilder()
            .WithEmail("inactive@email.com")
            .Active(false)
            .WithPasswordHash("passwordHash")
            .Build();
        
        await AddToDatabase(inactiveUser);
        
        var handler = CreateHandler();
        var command = new LoginEmployeeCommand("inactive@email.com", "password");
        
        // Act
        var result = await handler.Handle(command, CancellationToken.None);
        
        // Assert
        result.IsFailure.ShouldBeTrue();
        result.Error.ShouldBe(UserErrors.InvalidEmailOrPassword);
    }

    [Fact]
    public async Task Handle_ValidUser_SingleOrganization_ReturnsSuccess()
    {
        // Arrange
        var organizationId = Guid.NewGuid();
        var userId = Guid.NewGuid();
        var organizations = new List<Organization>();
        var organizationUsers = new List<OrganizationUser>();
        
        var organization = new OrganizationTestBuilder()
            .WithId(organizationId)
            .WithName("Test Organization")
            .Active()
            .Build();
        
        organizations.Add(organization);

        var user = new UserTestBuilder()
            .WithId(userId)
            .WithEmail("test@test.com")
            .Active()
            .WithPasswordHash("hashedPassword")
            .Build();
        
        var orgUser = new OrganizationUserTestBuilder()
            .WithUserId(userId)
            .WithOrganizationId(organizationId)
            .WithUser(user)
            .WithOrganization(organization)
            .WithRole(Role.Employee)
            .Active()
            .Build();

        user.OrganizationUsers = new List<OrganizationUser> { orgUser };
        organizationUsers.Add(orgUser);

        await AddToDatabase(user, organizations, organizationUsers);

        _mockPasswordManager.VerifyPassword("hashedPassword", "password")
            .Returns(true);

        _mockTokenProvider.Create(
                Arg.Is<User>(u => u.Email == "test@test.com" && u.Id == userId), 
                organizationId)
            .Returns("token123");

        var handler = CreateHandler();
        var command = new LoginEmployeeCommand("test@test.com", "password");
    
        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        result.Value.ShouldNotBeNull();
        result.Value.Token.ShouldBe("token123");
        result.Value.RequiresOrganizationSelection.ShouldBeFalse();
    }

    [Fact]
    public async Task Handle_ValidUser_ManyOrganizations_ReturnsSuccess()
    {
        // Arrange
        var organizationId = Guid.NewGuid();
        var userId = Guid.NewGuid();
        var organizations = new List<Organization>();
        var organizationUsers = new List<OrganizationUser>();
     
        var organization = new OrganizationTestBuilder()
            .WithId(organizationId)
            .WithName("Test Organization")
            .Active()
            .Build();
        
        var user = new UserTestBuilder()
            .WithId(userId)
            .WithEmail("test@test.com")
            .Active()
            .WithPasswordHash("hashedPassword")
            .Build();
        
        organizations.Add(organization);
        
        var orgUser = new OrganizationUserTestBuilder()
            .WithUserId(userId)
            .WithOrganizationId(organizationId)
            .WithUser(user)
            .WithOrganization(organization)
            .WithRole(Role.Employee)
            .Active()
            .Build();

        user.OrganizationUsers.Add(orgUser);
        organizationUsers.Add(orgUser);
        
        var secondOrganizationId = Guid.NewGuid();
        
        var secondOrganization = new OrganizationTestBuilder()
            .WithId(secondOrganizationId)
            .WithName("Test Organization")
            .Active()
            .Build();
        
        organizations.Add(secondOrganization);
        
        var secondOrgUser = new OrganizationUserTestBuilder()
            .WithUserId(userId)
            .WithOrganizationId(secondOrganizationId)
            .WithUser(user)
            .WithOrganization(secondOrganization)
            .WithRole(Role.OrganizationAdmin)
            .Active()
            .Build(); 
        
        user.OrganizationUsers.Add(secondOrgUser);
        organizationUsers.Add(secondOrgUser);
        await AddToDatabase(user, organizations, organizationUsers);
        
        _mockPasswordManager.VerifyPassword("hashedPassword", "password")
            .Returns(true);
        
        _mockTokenProvider.CreateTemporary(Arg.Is<User>(u => u.Id == userId))
            .Returns("token123temp");;
        
        var handler = CreateHandler();
        var command = new LoginEmployeeCommand("test@test.com", "password");
        
        // Act
        var result = await handler.Handle(command, CancellationToken.None);
        
        // Assert
        result.IsSuccess.ShouldBeTrue();
        result.Value.ShouldNotBeNull();
        result.Value.Token.ShouldBe("token123temp");
        result.Value.RequiresOrganizationSelection.ShouldBeTrue();
    }
    
    private LoginEmployeeCommandHandler CreateHandler()
    {
        return new LoginEmployeeCommandHandler(
            _dbContext,
            _mockPasswordManager,
            _mockTokenProvider);
    }
    
    private async Task AddToDatabase(User user, IEnumerable<Organization> organizations = null, IEnumerable<OrganizationUser> orgUsers = null)
    {
        if (organizations != null)
        {
            foreach (var organization in organizations)
            {
                _dbContext.Organizations.Add(organization);
            }
        }
        
        _dbContext.Users.Add(user);
        
        if (orgUsers != null)
        {
            foreach (var orgUser in orgUsers)
            {
                _dbContext.OrganizationUsers.Add(orgUser);
            }
        }
        
        await _dbContext.SaveChangesAsync();
        
        _dbContext.ChangeTracker.Clear();
    }

    public void Dispose()
    {
        _dbContext.Dispose();
    }

    
}
