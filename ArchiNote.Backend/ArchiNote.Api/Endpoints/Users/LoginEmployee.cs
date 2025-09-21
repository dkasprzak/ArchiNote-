using ArchiNote.Api.Extensions;
using ArchiNote.Api.Infrastructure;
using ArchiNote.Application.Abstractions.Messaging;
using ArchiNote.Application.Users.Login.Employee;
using ArchiNote.Application.Users.Login.Employee.LoginEmployee;

namespace ArchiNote.Api.Endpoints.Users;

internal sealed class LoginEmployee : IEndpoint
{
    public sealed record LoginEmployeeRequest(string Email, string Password);

    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("users/employee-login", async (
            LoginEmployeeRequest request, 
            ICommandHandler<LoginEmployeeCommand, LoginEmployeeResult> handler,
            CancellationToken cancellationToken
        ) =>
        {
            var command = new LoginEmployeeCommand(request.Email, request.Password);
            
            var result = await handler.Handle(command, cancellationToken);
            
            return result.Match(Results.Ok, CustomResults.Problem);
        })
        .WithTags(Tags.Users);
            
    }
}