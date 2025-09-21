using ArchiNote.Application.Abstractions.Messaging;

namespace ArchiNote.Application.Users.Login.Employee.SelectOrganization;

public sealed record SelectOrganizationCommand : ICommand<string>
{
    public Guid OrganizationId { get; set; }
}