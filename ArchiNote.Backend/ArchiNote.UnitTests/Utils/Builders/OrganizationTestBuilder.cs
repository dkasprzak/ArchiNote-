using ArchiNote.Domain.Organizations;
using ArchiNote.Domain.OrganizationUsers;

namespace ArchiNote.UnitTests.Utils.Builders;

public class OrganizationTestBuilder
{
    private Organization _org = new Organization()
    {
        Id = Guid.NewGuid(),
        IsActive = true
    };

    public OrganizationTestBuilder WithId(Guid organizationId)
    {
        _org.Id = organizationId;
        return this;
    }

    public OrganizationTestBuilder WithName(string fullName, string shortName = "TST")
    {
        _org.FullName = fullName;
        _org.ShortName = shortName;
        return this;
    }

    public OrganizationTestBuilder Active(bool active = true)
    {
        _org.IsActive = active;
        return this;
    }

    public OrganizationTestBuilder WithOrganizationUsers(params OrganizationUser[] orgUsers)
    {
        foreach (var orgUser in orgUsers)
        {
            orgUser.OrganizationId = _org.Id;
            orgUser.Organization = _org;
        }
        return this;
    }
    
    public Organization Build() =>  _org;
}