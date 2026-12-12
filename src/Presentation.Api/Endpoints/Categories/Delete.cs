using Application.Features.Categories.Commands;
using Infrastructure.Authorization;
using MediatR;
using Presentation.Api.Extensions;
using Presentation.Api.Infrastructure;

namespace Presentation.Api.Endpoints.Categories;

internal sealed class Delete : IEndpoint
{
    /// <summary>
    /// Deletes a category by ID.
    /// </summary>
    /// <returns>No content on success.</returns>
    /// <response code="204">Category deleted successfully.</response>
    /// <response code="401">Unauthorized.</response>
    /// <response code="403">Forbidden - missing categorias:write permission.</response>
    /// <response code="404">Category not found.</response>
    /// <response code="409">Category has associated products and cannot be deleted.</response>
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapDelete("api/v1/categories/{id}", async (
            Guid id,
            ISender sender,
            CancellationToken cancellationToken) =>
        {
            var command = new DeleteCategoryCommand(id);
            var result = await sender.Send(command, cancellationToken);

            return result.Match(
                () => Results.NoContent(),
                CustomResults.Problem);
        })
        .WithTags(Tags.Categories)
        .WithName("DeleteCategory")
        .RequireAuthorization(Permissions.CategoriesWrite)
        .Produces(StatusCodes.Status204NoContent)
        .ProducesProblem(StatusCodes.Status401Unauthorized)
        .ProducesProblem(StatusCodes.Status403Forbidden)
        .ProducesProblem(StatusCodes.Status404NotFound)
        .ProducesProblem(StatusCodes.Status409Conflict);
    }
}