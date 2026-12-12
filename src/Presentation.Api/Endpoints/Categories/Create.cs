using Application.Features.Categories.Commands;
using Infrastructure.Authorization;
using MediatR;
using Presentation.Api.Extensions;
using Presentation.Api.Infrastructure;

namespace Presentation.Api.Endpoints.Categories;

internal sealed class Create : IEndpoint
{
    private sealed class Request
    {
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
    }

    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("api/v1/categories", async (Request request, ISender sender, CancellationToken cancellationToken) =>
            {
                var command = new CreateCategoryCommand(request.Name, request.Description);

                var result = await sender.Send(command, cancellationToken);

                return result.Match(
                    id => Results.Created($"/api/v1/categories/{id}", id),
                    CustomResults.Problem);
            })
            .WithTags(Tags.Categories)
            .WithName("CreateCategory")
            .RequireAuthorization(Permissions.CategoriesWrite)
            .Produces<Guid>(StatusCodes.Status201Created)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status403Forbidden);
    }
}