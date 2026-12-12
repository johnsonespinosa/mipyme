using SharedKernel;

namespace Application.Features.Users.Errors;

public static class UserErrors
{
    public static Error NotFound(Guid userId)
    {
        return Error.NotFound(code: "Users.NotFound", description: $"No se encontró el usuario con el Id: {userId}");
    }

    public static Error Unauthorized()
    {
        return Error.Failure(code: "Users.Unauthorized", description: "No está autorizado para realizar esta acción.");
    }

    public static readonly Error NotFoundByEmail = Error.NotFound(
        code: "Users.NotFoundByEmail",
        description: "The user with the specified email was not found");

    public static readonly Error EmailNotUnique = Error.Conflict(
        code: "Users.EmailNotUnique",
        description: "The provided email is not unique");
}