using Application.Common.Data;
using Application.Common.DTOs;
using Application.Common.Messaging;
using Application.Features.Inventory.Errors;
using Microsoft.EntityFrameworkCore;
using SharedKernel;

namespace Application.Features.Inventory.Queries;

public sealed record GetInventoryByProductIdQuery(Guid ProductId) : IQuery<InventoryDto>;

internal sealed class GetInventoryByProductIdQueryHandler(IApplicationDbContext context)
    : IQueryHandler<GetInventoryByProductIdQuery, InventoryDto>
{
    public async Task<Result<InventoryDto>> Handle(GetInventoryByProductIdQuery query, CancellationToken cancellationToken)
    {
        var result = await (
            from i in context.Inventories.AsNoTracking()
            join p in context.Products.AsNoTracking() on i.ProductId equals p.Id
            where i.ProductId == query.ProductId
            select new InventoryDto(
                p.Id,
                p.Name,
                p.Sku != null ? p.Sku.Value : null,
                i.Available,
                i.Reserved,
                i.Minimum,
                i.Available <= i.Minimum,
                i.CreatedAt,
                i.UpdatedAt)
        ).FirstOrDefaultAsync(cancellationToken);

        return result is null
            ? Result.Failure<InventoryDto>(InventoryErrors.NotFound)
            : Result.Success(result);
    }
}
