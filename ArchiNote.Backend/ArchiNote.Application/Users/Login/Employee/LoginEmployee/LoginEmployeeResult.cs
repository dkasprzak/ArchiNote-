namespace ArchiNote.Application.Users.Login.Employee.LoginEmployee;

public sealed record LoginEmployeeResult
{
    public string Token { get; set; }
    public List<AvailableOrganization> AvailableOrganizations { get; set; }
    public bool RequiresOrganizationSelection {get; set;}
}

public sealed record AvailableOrganization
{
    public Guid Id { get; set; }
    public string FullName { get; set; }
    public string Shortcut { get; set; }
}