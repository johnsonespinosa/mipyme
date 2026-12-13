using Application.Features.Products.Commands;
using Infrastructure.Authorization;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Presentation.Api.Extensions;
using Presentation.Api.Infrastructure;

namespace Presentation.Api.Endpoints.Products;

internal sealed class Create : IEndpoint
{
    private sealed class Request
    {
        public Guid CategoryId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string? Sku { get; set; }
    }

    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("api/v1/products", async (
                [FromBody] Request request,
                [FromServices] ISender sender,
                CancellationToken cancellationToken) =>
            {
                var command = new CreateProductCommand(request.CategoryId, request.Name, request.Description, request.Price, request.Sku);

                var result = await sender.Send(command, cancellationToken);

                return result.Match(
                    id => Results.Created($"/api/v1/products/{id}", id),
                    CustomResults.Problem);
            })
            .WithTags(Tags.Products)
            .WithName("CreateProduct")
            .RequireAuthorization(Permissions.ProductsWrite)
            .Produces<Guid>(StatusCodes.Status201Created)
            .ProducesProblem(StatusCodes.Status400BadRequest)       // validación de campos
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status403Forbidden)
            .ProducesProblem(StatusCodes.Status404NotFound)         // categoryId no existe
            .ProducesProblem(StatusCodes.Status409Conflict);        // SKU duplicado
    }
}