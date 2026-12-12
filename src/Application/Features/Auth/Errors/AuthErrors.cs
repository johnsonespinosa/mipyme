using SharedKernel;

namespace Application.Features.Auth.Errors;

public static class AuthErrors
{
    public static readonly Error InvalidCredentials = Error.Unauthorized(
        code: "Auth.InvalidCredentials",
        description: "Credenciales inválidas.");
}
