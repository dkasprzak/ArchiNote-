using ArchiNote.Domain.Organizations;
using ArchiNote.Domain.OrganizationUsers;
using ArchiNote.Domain.Users;

namespace ArchiNote.UnitTests.Utils.Builders;

public class OrganizationUserTestBuilder
{
    private OrganizationUser _orgUser = new ()
    {         
        UserId = Guid.NewGuid(),
        OrganizationId = Guid.NewGuid(),
        Role = Role.Employee,
        IsActive = true 
    };

    public OrganizationUserTestBuilder WithUserId(Guid userId)
    {
        _orgUser.UserId = userId;
        return this;
    }

    public OrganizationUserTestBuilder WithOrganizationId(Guid organizationId)
    {
        _orgUser.OrganizationId = organizationId;
        return this;    
    }

    public OrganizationUserTestBuilder WithRole(Role role)
    {
        _orgUser.Role = role;
        return this;
    }
    
    public OrganizationUserTestBuilder WithUser(User user)
    {
        _orgUser.UserId = user.Id;
        _orgUser.User = user;
        return this;
    }
    
    public OrganizationUserTestBuilder WithOrganization(Organization organization)
    {
        _orgUser.OrganizationId = organization.Id;
        _orgUser.Organization = organization;
        return this;
    }

    public OrganizationUserTestBuilder Active(bool active = true)
    {
        _orgUser.IsActive = active;
        return this;
    }
    
    public OrganizationUser Build() => _orgUser;
}