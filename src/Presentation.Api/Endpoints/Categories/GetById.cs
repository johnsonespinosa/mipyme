using Application.Common.DTOs;
using Application.Features.Categories.Queries;
using MediatR;
using Presentation.Api.Extensions;
using Presentation.Api.Infrastructure;

namespace Presentation.Api.Endpoints.Categories;

internal sealed class GetById : IEndpoint
{
    /// <summary>
    /// Gets a category by ID.
    /// </summary>
    /// <returns>The category if found.</returns>
    /// <response code="200">Category retrieved successfully.</response>
    /// <response code="401">Unauthorized.</response>
    /// <response code="403">Forbidden - missing categorias:read permission.</response>
    /// <response code="404">Category not found.</response>
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("api/v1/categories/{id:guid}", async (
            Guid id,
            ISender sender,
            CancellationToken cancellationToken) =>
        {
            var query = new GetCategoryByIdQuery(id);
            var result = await sender.Send(query, cancellationToken);

            return result.Match(
                category => Results.Ok(category),
                CustomResults.Problem);
        })
        .WithTags(Tags.Categories)
        .WithName("GetCategoryById")
        .Produces<CategoryDto>(StatusCodes.Status200OK)
        .ProducesProblem(StatusCodes.Status401Unauthorized)
        .ProducesProblem(StatusCodes.Status403Forbidden)
        .ProducesProblem(StatusCodes.Status404NotFound);
    }
}