using ArchiNote.Api.Extensions;
using ArchiNote.Api.Infrastructure;
using ArchiNote.Application.Abstractions.Messaging;
using ArchiNote.Application.Users.Login;
using ArchiNote.Application.Users.Login.Customer;
using ArchiNote.SharedKernel;

namespace ArchiNote.Api.Endpoints.Users;

internal sealed class LoginCustomer : IEndpoint
{
    public sealed record LoginCustomerRequest(string Email, string Password);

    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("users/customer-login", async (
                LoginCustomerRequest request,
                ICommandHandler<LoginCustomerCommand, string> handler,
                CancellationToken cancellationToken) =>
            {
                var command = new LoginCustomerCommand(request.Email, request.Password);

               var result = await handler.Handle(command, cancellationToken);

                return result.Match(Results.Ok, CustomResults.Problem);
            })
            .WithTags(Tags.Users);    }
}