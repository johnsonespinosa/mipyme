using Application.Common.Data;
using Application.Common.DTOs;
using Application.Common.Messaging;
using Application.Features.Inventory.Errors;
using Domain.Enums;
using Microsoft.EntityFrameworkCore;
using SharedKernel;

namespace Application.Features.Inventory.Queries;

public sealed record GetInventoryMovementsQuery(
    Guid? ProductId,
    string? Type,
    DateTime? From,
    DateTime? To,
    int Page = 1,
    int PageSize = 20) : IQuery<PagedResult<InventoryMovementDto>>;

internal sealed class GetInventoryMovementsQueryHandler(IApplicationDbContext context)
    : IQueryHandler<GetInventoryMovementsQuery, PagedResult<InventoryMovementDto>>
{
    public async Task<Result<PagedResult<InventoryMovementDto>>> Handle(
        GetInventoryMovementsQuery query,
        CancellationToken cancellationToken)
    {
        var page = query.Page < 1 ? 1 : query.Page;
        var pageSize = query.PageSize is < 1 or > 100 ? 20 : query.PageSize;

        var from = query.From;
        var to = query.To;

        if (from.HasValue && to.HasValue && from.Value > to.Value)
        {
            return Result.Failure<PagedResult<InventoryMovementDto>>(InventoryErrors.InvalidDateRange);
        }

        var movementsQuery = context.InventoryMovements.AsNoTracking();

        if (query.ProductId.HasValue)
        {
            var productId = query.ProductId.Value;
            movementsQuery = movementsQuery.Where(movement => movement.ProductId == productId);
        }

        if (!string.IsNullOrWhiteSpace(query.Type))
        {
            if (!Enum.TryParse<InventoryMovementType>(query.Type, ignoreCase: true, out var movementType) ||
                !Enum.IsDefined(movementType) ||
                !string.Equals(query.Type.Trim(), movementType.ToString(), StringComparison.OrdinalIgnoreCase))
            {
                return Result.Failure<PagedResult<InventoryMovementDto>>(InventoryErrors.InvalidMovementType);
            }

            movementsQuery = movementsQuery.Where(movement => movement.Type == movementType);
        }

        if (from.HasValue)
        {
            var fromDate = from.Value;
            movementsQuery = movementsQuery.Where(movement => movement.CreatedAt >= fromDate);
        }

        if (to.HasValue)
        {
            var toDate = to.Value;
            movementsQuery = movementsQuery.Where(movement => movement.CreatedAt <= toDate);
        }

        var totalItems = await movementsQuery.CountAsync(cancellationToken);

        var items = await (
            from movement in movementsQuery
            join product in context.Products.AsNoTracking()
                on movement.ProductId equals product.Id
            orderby movement.CreatedAt descending, movement.Id descending
            select new InventoryMovementDto(
                movement.Id,
                movement.ProductId,
                product.Name,
                movement.Type.ToString(),
                movement.Quantity,
                movement.Reason,
                movement.UserId,
                movement.CreatedAt))
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        var totalPages = (int)Math.Ceiling((double)totalItems / pageSize);

        return Result.Success(new PagedResult<InventoryMovementDto>(
            items,
            totalItems,
            totalPages,
            page,
            pageSize));
    }
}
