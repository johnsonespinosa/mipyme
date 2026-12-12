using Application.Common.Authentication;
using Application.Common.Data;
using Application.Common.Messaging;
using Application.Features.Users.Errors;
using Microsoft.EntityFrameworkCore;
using SharedKernel;

namespace Application.Features.Users.Commands;

public sealed record LoginUserCommand(string Email, string Password) : ICommand<string>;

internal sealed class LoginUserCommandHandler(
    IApplicationDbContext context,
    IPasswordHasher passwordHasher,
    ITokenProvider tokenProvider) : ICommandHandler<LoginUserCommand, string>
{
    public async Task<Result<string>> Handle(LoginUserCommand command, CancellationToken cancellationToken)
    {
        var user = await context.Users
            .AsNoTracking()
            .SingleOrDefaultAsync(u => u.Email == command.Email, cancellationToken);

        if (user is null)
        {
            return Result.Failure<string>(UserErrors.NotFoundByEmail);
        }

        var verified = passwordHasher.VerifyPassword(command.Password, user.PasswordHash);

        if (!verified)
        {
            return Result.Failure<string>(UserErrors.NotFoundByEmail);
        }

        var token = tokenProvider.Create(user);

        return Result.Success(token);
    }
}