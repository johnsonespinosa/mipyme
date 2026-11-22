using Application.Common.Data;
using Application.Common.DTOs;
using Application.Common.Messaging;
using Microsoft.EntityFrameworkCore;
using SharedKernel;

namespace Application.Features.Products.Queries.GetProducts;

public record GetProductsQuery(string? Name, Guid? CategoryId) : IQuery<IEnumerable<ProductDto>>;

internal sealed class GetProductsQueryHandler(IApplicationDbContext context) : IQueryHandler<GetProductsQuery, IEnumerable<ProductDto>>
{
    public async Task<Result<IEnumerable<ProductDto>>> Handle(GetProductsQuery request, CancellationToken cancellationToken)
    {
        var items = await context.Products
            .Where(product => product.CategoryId == request.CategoryId)
            .Select(product => new ProductDto(
                product.Id,
                new CategoryDto(product.CategoryId, product.Category!.Name),
                product.Name,
                product.Description,
                product.Price.Value,
                product.CreatedAt,
                product.Sku))
            .ToListAsync(cancellationToken: cancellationToken);
        
        return Result.Success<IEnumerable<ProductDto>>(items);
    }
}