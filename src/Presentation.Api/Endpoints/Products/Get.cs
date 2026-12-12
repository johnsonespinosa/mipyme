using Application.Common.DTOs;
using Application.Features.Products.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Presentation.Api.Extensions;
using Presentation.Api.Infrastructure;

namespace Presentation.Api.Endpoints.Products;

internal sealed class Get : IEndpoint
{
    /// <summary>
    /// Gets a paginated list of products.
    /// </summary>
    /// <returns>A paginated list of products.</returns>
    /// <response code="200">Products retrieved successfully.</response>
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("api/v1/products", async (
            [FromServices] ISender sender,
            CancellationToken cancellationToken,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20) =>
        {
            var query = new GetProductsQuery(page, pageSize);
            var result = await sender.Send(query, cancellationToken);

            return result.Match(
                paged => Results.Ok(paged),
                CustomResults.Problem);
        })
        .WithTags(Tags.Products)
        .WithName("GetProducts")
        .AllowAnonymous()
        .Produces<PagedResult<ProductDto>>(StatusCodes.Status200OK);
    }
}
