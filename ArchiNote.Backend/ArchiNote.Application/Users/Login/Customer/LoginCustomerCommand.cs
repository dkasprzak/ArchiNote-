using ArchiNote.Application.Abstractions.Messaging;

namespace ArchiNote.Application.Users.Login.Customer;

public sealed record LoginCustomerCommand(string Email, string Password) : ICommand<string>;
