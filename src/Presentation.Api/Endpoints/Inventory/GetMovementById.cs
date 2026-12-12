using Application.Common.DTOs;
using Application.Features.Inventory.Queries;
using Infrastructure.Authorization;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Presentation.Api.Extensions;
using Presentation.Api.Infrastructure;

namespace Presentation.Api.Endpoints.Inventory;

internal sealed class GetMovementById : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("api/v1/inventory/movements/{id:guid}", async (
                Guid id,
                [FromServices] ISender sender,
                CancellationToken cancellationToken) =>
            {
                var result = await sender.Send(new GetInventoryMovementByIdQuery(id), cancellationToken);

                return result.Match(
                    movement => Results.Ok(movement),
                    CustomResults.Problem);
            })
            .WithTags(Tags.Inventory)
            .WithName("GetInventoryMovementById")
            .RequireAuthorization(Permissions.InventoryRead)
            .Produces<InventoryMovementDto>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status403Forbidden)
            .ProducesProblem(StatusCodes.Status404NotFound);
    }
}
