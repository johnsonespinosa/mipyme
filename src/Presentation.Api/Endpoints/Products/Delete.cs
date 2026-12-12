using Application.Features.Products.Commands;
using Infrastructure.Authorization;
using MediatR;
using Presentation.Api.Endpoints;
using Presentation.Api.Extensions;
using Presentation.Api.Infrastructure;
using Swashbuckle.AspNetCore.Annotations;

namespace Presentation.Api.Endpoints.Products;

internal sealed class Delete : IEndpoint
{
    /// <summary>
    /// Deletes a product by ID.
    /// </summary>
    /// <returns>No content on success.</returns>
    /// <response code="204">Product deleted successfully.</returns>
    /// <response code="401">Unauthorized.</response>
    /// <response code="403">Forbidden - missing productos:write permission.</response>
    /// <response code="404">Product not found.</response>
    /// <response code="409">Product has associated orders and cannot be deleted.</response>
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapDelete("api/v1/products/{id:guid}", async (
            Guid id,
            ISender sender,
            CancellationToken cancellationToken) =>
        {
            var command = new DeleteProductCommand(id);
            var result = await sender.Send(command, cancellationToken);

            return result.Match(
                () => Results.NoContent(),
                CustomResults.Problem);
        })
        .WithTags(Tags.Products)
        .WithName("DeleteProduct")
        .RequireAuthorization(Permissions.ProductsWrite)
        .Produces(StatusCodes.Status204NoContent)
        .ProducesProblem(StatusCodes.Status401Unauthorized)
        .ProducesProblem(StatusCodes.Status403Forbidden)
        .ProducesProblem(StatusCodes.Status404NotFound)
        .ProducesProblem(StatusCodes.Status409Conflict);
    }
}
