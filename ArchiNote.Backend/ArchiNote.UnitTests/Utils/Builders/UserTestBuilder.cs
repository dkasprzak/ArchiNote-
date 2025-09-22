using ArchiNote.Domain.OrganizationUsers;
using ArchiNote.Domain.Users;

namespace ArchiNote.UnitTests.Utils.Builders;

public class UserTestBuilder
{
    private User _user = new ()
    {
        Id = Guid.NewGuid(),
        FirstName = "John",
        LastName = "Doe",
        Email = "test@example.com",
        IsActive = true,
        PasswordHash = "defaultHash",
        OrganizationUsers = new List<OrganizationUser>()
    };

    public UserTestBuilder WithId(Guid id)
    {
        _user.Id = id;
        return this;
    }
    
    public UserTestBuilder WithEmail(string email)
    {
        _user.Email = email;
        return this;
    }

    public UserTestBuilder Active(bool isActive = true)
    {
        _user.IsActive = isActive;
        return this;
    }

    public UserTestBuilder WithPasswordHash(string hash)
    {
        _user.PasswordHash = hash;
        return this;
    }

    public UserTestBuilder WithOrganizationUsers(params OrganizationUser[] orgUsers)
    {
        foreach (var orgUser in orgUsers)
        {
            orgUser.UserId = _user.Id;
            orgUser.User = _user;
        }
        return this;
    }
    
    public User Build() =>  _user;
}