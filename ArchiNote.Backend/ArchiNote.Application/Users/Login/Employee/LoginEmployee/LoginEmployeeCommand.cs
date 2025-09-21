using ArchiNote.Application.Abstractions.Messaging;

namespace ArchiNote.Application.Users.Login.Employee.LoginEmployee;

public sealed record LoginEmployeeCommand(string Email, string Password) : ICommand<LoginEmployeeResult>;