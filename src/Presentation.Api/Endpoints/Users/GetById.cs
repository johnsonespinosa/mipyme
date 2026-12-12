using Application.Features.Users.Queries;
using Infrastructure.Authorization;
using MediatR;
using Presentation.Api.Extensions;
using Presentation.Api.Infrastructure;

namespace Presentation.Api.Endpoints.Users;

internal sealed class GetById : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("api/v1/users/{userId:guid}", async (Guid userId, ISender sender, CancellationToken cancellationToken) =>
            {
                var query = new GetUserByIdQuery(userId);

                var result = await sender.Send(query, cancellationToken);

                return result.Match(Results.Ok, CustomResults.Problem);
            })
            .HasPermission(Permissions.UsersRead)
            .WithTags(Tags.Users);
    }
}