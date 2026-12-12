using Application.Common.DTOs;
using Application.Features.Products.Queries;
using MediatR;
using Presentation.Api.Extensions;
using Presentation.Api.Infrastructure;

namespace Presentation.Api.Endpoints.Products;

internal sealed class GetById : IEndpoint
{
    /// <summary>
    /// Gets a product by ID.
    /// </summary>
    /// <returns>The product if found.</returns>
    /// <response code="200">Product retrieved successfully.</response>
    /// <response code="404">Product not found.</response>
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("api/v1/products/{id:guid}", async (
            Guid id,
            ISender sender,
            CancellationToken cancellationToken) =>
        {
            var query = new GetProductByIdQuery(id);
            var result = await sender.Send(query, cancellationToken);

            return result.Match(
                product => Results.Ok(product),
                CustomResults.Problem);
        })
        .WithTags(Tags.Products)
        .WithName("GetProductById")
        .AllowAnonymous()
        .Produces<ProductDto>(StatusCodes.Status200OK)
        .ProducesProblem(StatusCodes.Status404NotFound);
    }
}
