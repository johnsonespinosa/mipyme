using Application.Common.DTOs;
using Application.Features.Products.Commands;
using Infrastructure.Authorization;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Presentation.Api.Endpoints;
using Presentation.Api.Extensions;
using Presentation.Api.Infrastructure;
using Swashbuckle.AspNetCore.Annotations;

namespace Presentation.Api.Endpoints.Products;

internal sealed class Update : IEndpoint
{
    private sealed class Request
    {
        public Guid CategoryId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
    }

    /// <summary>
    /// Updates an existing product.
    /// </summary>
    /// <returns>The updated product.</returns>
    /// <response code="200">Product updated successfully.</returns>
    /// <response code="400">Validation error.</returns>
    /// <response code="401">Unauthorized.</response>
    /// <response code="403">Forbidden - missing productos:write permission.</response>
    /// <response code="404">Product not found.</returns>
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPut("api/v1/products/{id:guid}", async (
            Guid id,
            [FromBody] Request request,
            ISender sender,
            CancellationToken cancellationToken) =>
        {
            var command = new UpdateProductCommand(id, request.CategoryId, request.Name, request.Description, request.Price);
            var result = await sender.Send(command, cancellationToken);

            return result.Match(
                product => Results.Ok(product),
                CustomResults.Problem);
        })
        .WithTags(Tags.Products)
        .WithName("UpdateProduct")
        .RequireAuthorization(Permissions.ProductsWrite)
        .Produces<ProductDto>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status400BadRequest)
        .ProducesProblem(StatusCodes.Status401Unauthorized)
        .ProducesProblem(StatusCodes.Status403Forbidden)
        .ProducesProblem(StatusCodes.Status404NotFound);
    }
}
