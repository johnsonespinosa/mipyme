using Application.Common.DTOs;
using Application.Features.Categories.Queries;
using MediatR;
using Presentation.Api.Extensions;
using Presentation.Api.Infrastructure;

namespace Presentation.Api.Endpoints.Categories;

internal sealed class GetAll : IEndpoint
{
    /// <summary>
    /// Gets all categories.
    /// </summary>
    /// <returns>A list of categories.</returns>
    /// <response code="200">Categories retrieved successfully.</response>
    /// <response code="401">Unauthorized.</response>
    /// <response code="403">Forbidden - missing categorias:read permission.</response>
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("api/v1/categories", async (
            ISender sender,
            CancellationToken cancellationToken) =>
        {
            var query = new GetCategoriesQuery();
            var result = await sender.Send(query, cancellationToken);

            return result.Match(
                categories => Results.Ok(categories),
                CustomResults.Problem);
        })
        .WithTags(Tags.Categories)
        .WithName("GetCategories")
        .Produces<List<CategoryDto>>(StatusCodes.Status200OK)
        .ProducesProblem(StatusCodes.Status401Unauthorized)
        .ProducesProblem(StatusCodes.Status403Forbidden);
    }
}