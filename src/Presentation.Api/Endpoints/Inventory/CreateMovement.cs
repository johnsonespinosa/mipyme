using Application.Features.Inventory.Commands;
using Infrastructure.Authorization;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Presentation.Api.Extensions;
using Presentation.Api.Infrastructure;

namespace Presentation.Api.Endpoints.Inventory;

internal sealed class CreateMovement : IEndpoint
{
    private sealed class Request
    {
        public Guid ProductId { get; set; }
        public string Type { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public string Reason { get; set; } = string.Empty;
    }

    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("api/v1/inventory/movements", async (
                [FromBody] Request request,
                [FromServices] ISender sender,
                CancellationToken cancellationToken) =>
            {
                var command = new CreateInventoryMovementCommand(
                    request.ProductId,
                    request.Type,
                    request.Quantity,
                    request.Reason);

                var result = await sender.Send(command, cancellationToken);

                // TODO(US-32): agregar Location header cuando GET /inventory/movements/{id} exista.
                return result.Match(
                    response => Results.Created((string?)null, response),
                    CustomResults.Problem);
            })
            .WithTags(Tags.Inventory)
            .WithName("CreateInventoryMovement")
            .RequireAuthorization(Permissions.InventoryWrite)
            .Produces<CreateInventoryMovementResponse>(StatusCodes.Status201Created)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status403Forbidden)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status409Conflict);
    }
}
