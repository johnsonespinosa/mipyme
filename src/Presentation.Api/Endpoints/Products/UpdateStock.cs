using Application.Features.Products.Commands;
using Infrastructure.Authorization;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Presentation.Api.Extensions;
using Presentation.Api.Infrastructure;

namespace Presentation.Api.Endpoints.Products;

internal sealed class UpdateStock : IEndpoint
{
    private sealed class Request
    {
        public Guid ProductId { get; set; }
        public int Quantity { get; set; }
    }

    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPut("api/v1/products/{id:guid}/update-stock", async (
                [FromBody] Request request,
                [FromServices] ISender sender,
                CancellationToken cancellationToken) =>
            {
                var command = new UpdateStockCommand(request.ProductId, request.Quantity);

                var result = await sender.Send(command, cancellationToken);

                return result.Match(Results.NoContent, CustomResults.Problem);
            })
            .WithTags(Tags.Products)
            .RequireAuthorization(Permissions.InventoryWrite);
    }
}