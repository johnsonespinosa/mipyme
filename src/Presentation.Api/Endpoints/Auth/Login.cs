using Application.Features.Auth.Login;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Presentation.Api.Extensions;
using Presentation.Api.Infrastructure;

namespace Presentation.Api.Endpoints.Auth;

internal sealed class Login : IEndpoint
{
    private sealed record Request(string Email, string Password);

    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("api/v1/auth/login", async (
                [FromBody] Request request,
                [FromServices] ISender sender,
                CancellationToken cancellationToken) =>
            {
                var command = new LoginCommand(request.Email, request.Password);

                var result = await sender.Send(command, cancellationToken);

                return result.Match(
                    token => Results.Ok(new LoginResponse(
                        token.Token,
                        (int)(token.ExpiresAt - DateTime.UtcNow).TotalSeconds,
                        "Bearer")),
                    CustomResults.Problem);
            })
            .WithTags(Tags.Auth)
            .WithName("Login")
            .AllowAnonymous()
            .Produces<LoginResponse>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status401Unauthorized);
    }
}
