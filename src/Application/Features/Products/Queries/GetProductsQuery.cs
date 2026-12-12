using Application.Common.Data;
using Application.Common.DTOs;
using Application.Common.Messaging;
using Microsoft.EntityFrameworkCore;
using SharedKernel;

namespace Application.Features.Products.Queries;

public sealed record GetProductsQuery(int Page = 1, int PageSize = 20)
    : IQuery<PagedResult<ProductDto>>;

internal sealed class GetProductsQueryHandler(IApplicationDbContext context)
    : IQueryHandler<GetProductsQuery, PagedResult<ProductDto>>
{
    public async Task<Result<PagedResult<ProductDto>>> Handle(
        GetProductsQuery query,
        CancellationToken cancellationToken)
    {
        if (query.Page < 1)
        {
            query = query with { Page = 1 };
        }

        if (query.PageSize is < 1 or > 100)
        {
            query = query with { PageSize = 20 };
        }

        var totalItems = await context.Products
            .CountAsync(cancellationToken);

        var items = await context.Products
            .Include(product => product.Inventory)
            .OrderBy(product => product.Name)
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .Select(product => new ProductDto(
                product.Id,
                new CategoryDto(product.CategoryId, product.Category!.Name, product.Category.Description),
                product.Name,
                product.Description,
                product.Price.Value,
                product.CreatedAt,
                product.Sku.Value,
                product.Inventory!.Available))
            .ToListAsync(cancellationToken);

        var totalPages = (int)Math.Ceiling((double)totalItems / query.PageSize);

        return Result.Success(new PagedResult<ProductDto>(
            items,
            totalItems,
            totalPages,
            query.Page,
            query.PageSize));
    }
}
