using Application.Common.Authentication;
using Application.Common.Data;
using Application.Common.Messaging;
using Application.Features.Auth.Errors;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SharedKernel;

namespace Application.Features.Auth.Login;

public sealed record LoginCommand(string Email, string Password) : ICommand<AccessTokenResult>;

internal sealed class LoginCommandHandler(
    IApplicationDbContext context,
    IPasswordHasher passwordHasher,
    ITokenProvider tokenProvider,
    ILogger<LoginCommandHandler> logger) : ICommandHandler<LoginCommand, AccessTokenResult>
{
    public async Task<Result<AccessTokenResult>> Handle(
        LoginCommand command,
        CancellationToken cancellationToken)
    {
        var normalizedEmail = command.Email.Trim().ToLowerInvariant();

        var user = await context.Users
            .SingleOrDefaultAsync(u => u.Email == normalizedEmail, cancellationToken);

        if (user is null)
        {
            return Result.Failure<AccessTokenResult>(AuthErrors.InvalidCredentials);
        }

        if (!passwordHasher.VerifyPassword(command.Password, user.PasswordHash))
        {
            return Result.Failure<AccessTokenResult>(AuthErrors.InvalidCredentials);
        }

        if (!user.IsActive)
        {
            logger.LogWarning("Login attempt for inactive user {UserId}", user.Id);
            return Result.Failure<AccessTokenResult>(AuthErrors.InvalidCredentials);
        }

        user.UpdateLastLogin();
        await context.SaveChangesAsync(cancellationToken);

        var token = tokenProvider.Create(user);

        return Result.Success(token);
    }
}
