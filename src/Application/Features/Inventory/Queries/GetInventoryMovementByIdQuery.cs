using Application.Common.Data;
using Application.Common.DTOs;
using Application.Common.Messaging;
using Application.Features.Inventory.Errors;
using Microsoft.EntityFrameworkCore;
using SharedKernel;

namespace Application.Features.Inventory.Queries;

public sealed record GetInventoryMovementByIdQuery(Guid Id) : IQuery<InventoryMovementDto>;

internal sealed class GetInventoryMovementByIdQueryHandler(IApplicationDbContext context)
    : IQueryHandler<GetInventoryMovementByIdQuery, InventoryMovementDto>
{
    public async Task<Result<InventoryMovementDto>> Handle(
        GetInventoryMovementByIdQuery query,
        CancellationToken cancellationToken)
    {
        var movement = await (
            from m in context.InventoryMovements.AsNoTracking()
            join p in context.Products.AsNoTracking()
                on m.ProductId equals p.Id
            where m.Id == query.Id
            select new InventoryMovementDto(
                m.Id,
                m.ProductId,
                p.Name,
                m.Type.ToString(),
                m.Quantity,
                m.Reason,
                m.UserId,
                m.CreatedAt))
            .FirstOrDefaultAsync(cancellationToken);

        return movement is null
            ? Result.Failure<InventoryMovementDto>(InventoryErrors.MovementNotFound)
            : Result.Success(movement);
    }
}
