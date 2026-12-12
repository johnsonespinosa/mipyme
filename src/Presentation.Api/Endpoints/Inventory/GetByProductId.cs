using Application.Features.Inventory.Queries;
using Application.Features.Inventory.Errors;
using Application.Common.DTOs;
using Infrastructure.Authorization;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Presentation.Api.Extensions;
using Presentation.Api.Infrastructure;
using Swashbuckle.AspNetCore.Annotations;

namespace Presentation.Api.Endpoints.Inventory;

internal sealed class GetByProductId : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("api/v1/inventory/{productId:guid}", async (
                Guid productId,
                [FromServices] ISender sender,
                CancellationToken cancellationToken) =>
            {
                var query = new GetInventoryByProductIdQuery(productId);

                var result = await sender.Send(query, cancellationToken);

                return result.Match(
                    inventory => Results.Ok(inventory),
                    CustomResults.Problem);
            })
            .WithTags(Tags.Inventory)
            .WithName("GetInventoryByProductId")
            .RequireAuthorization(Permissions.InventoryRead)
            .Produces<InventoryDto>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status403Forbidden)
            .ProducesProblem(StatusCodes.Status404NotFound);
    }
}
