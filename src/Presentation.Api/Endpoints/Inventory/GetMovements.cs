using Application.Common.DTOs;
using Application.Features.Inventory.Queries;
using Infrastructure.Authorization;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Presentation.Api.Extensions;
using Presentation.Api.Infrastructure;

namespace Presentation.Api.Endpoints.Inventory;

internal sealed class GetMovements : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("api/v1/inventory/movements", async (
                [FromServices] ISender sender,
                [FromQuery] Guid? productId,
                [FromQuery] string? type,
                [FromQuery] DateTime? from,
                [FromQuery] DateTime? to,
                [FromQuery] int? page,
                [FromQuery] int? pageSize,
                CancellationToken cancellationToken) =>
            {
                var query = new GetInventoryMovementsQuery(
                    productId,
                    type,
                    from,
                    to,
                    page ?? 1,
                    pageSize ?? 20);

                var result = await sender.Send(query, cancellationToken);

                return result.Match(
                    movements => Results.Ok(movements),
                    CustomResults.Problem);
            })
            .WithTags(Tags.Inventory)
            .WithName("GetInventoryMovements")
            .RequireAuthorization(Permissions.InventoryRead)
            .Produces<PagedResult<InventoryMovementDto>>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status403Forbidden);
    }
}
