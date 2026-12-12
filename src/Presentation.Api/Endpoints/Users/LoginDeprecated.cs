namespace Presentation.Api.Endpoints.Users;

internal sealed class LoginDeprecated : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("api/v1/users/login", () => Results.Problem(
                title: "Endpoint deprecated",
                detail: "POST /api/v1/users/login fue reemplazado por POST /api/v1/auth/login.",
                statusCode: StatusCodes.Status410Gone))
            .WithTags(Tags.Users)
            .WithName("LoginDeprecated")
            .AllowAnonymous();
    }
}
