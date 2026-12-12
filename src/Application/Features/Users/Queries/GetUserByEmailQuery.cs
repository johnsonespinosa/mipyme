using Application.Common.Authentication;
using Application.Common.Data;
using Application.Common.DTOs;
using Application.Common.Messaging;
using Application.Features.Users.Errors;
using Microsoft.EntityFrameworkCore;
using SharedKernel;

namespace Application.Features.Users.Queries;

public sealed record GetUserByEmailQuery(string Email) : IQuery<UserDto>;

internal sealed class GetUserByEmailQueryHandler(IApplicationDbContext context, IUserContext userContext)
    : IQueryHandler<GetUserByEmailQuery, UserDto>
{
    public async Task<Result<UserDto>> Handle(GetUserByEmailQuery query, CancellationToken cancellationToken)
    {
        var userDto = await context.Users
            .Where(user => user.Email == query.Email)
            .Select(user => new UserDto
            {
                Id = user.Id,
                Email = user.Email,
                Role = user.Role,
                IsActive = user.IsActive,
                CreatedAt = user.CreatedAt,
                LastLoginAt = user.LastLoginAt
            })
            .SingleOrDefaultAsync(cancellationToken);

        if (userDto is null)
        {
            return Result.Failure<UserDto>(UserErrors.NotFoundByEmail);
        }

        return userDto.Id != userContext.UserId ? Result.Failure<UserDto>(UserErrors.Unauthorized()) : userDto;
    }
}