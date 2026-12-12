using Application.Common.Authentication;
using Application.Common.Data;
using Application.Common.Messaging;
using Application.Features.Users.Errors;
using Domain.Entities;
using Domain.Events;
using MediatR;
using Microsoft.EntityFrameworkCore;
using SharedKernel;

namespace Application.Features.Users.Commands;

public sealed record RegisterUserCommand(string Email, string Password)
    : ICommand<Guid>;
    
internal sealed class RegisterUserCommandHandler(IApplicationDbContext context, IPasswordHasher passwordHasher, IUserContext userContext)
    : ICommandHandler<RegisterUserCommand, Guid>
{
    public async Task<Result<Guid>> Handle(RegisterUserCommand command, CancellationToken cancellationToken)
    {
        if (await context.Users.AnyAsync(user => user.Email == command.Email, cancellationToken))
        {
            return Result.Failure<Guid>(UserErrors.EmailNotUnique);
        }

        var userCreated = User.Create(command.Email, passwordHasher.HashPassword(command.Password), userContext.Role);

        userCreated.Raise(new UserRegisteredDomainEvent(userCreated.Id));

        context.Users.Add(userCreated);

        await context.SaveChangesAsync(cancellationToken);

        return Result.Success(userCreated.Id);
    }
}

internal sealed class UserRegisteredDomainEventHandler : INotificationHandler<UserRegisteredDomainEvent>
{
    public Task Handle(UserRegisteredDomainEvent notification, CancellationToken cancellationToken)
    {
        // TODO: Send an email verification link, etc.
        return Task.CompletedTask;
    }
}