using Application.Common.Data;
using Application.Common.DTOs;
using Application.Common.Messaging;
using Application.Features.Products.Errors;
using Microsoft.EntityFrameworkCore;
using SharedKernel;

namespace Application.Features.Products.Queries;

public record GetProductByIdQuery(Guid Id) : IQuery<ProductDto>;

internal sealed class GetProductByIdQueryHandler(IApplicationDbContext context)
    : IQueryHandler<GetProductByIdQuery, ProductDto>
{
    public async Task<Result<ProductDto>> Handle(
        GetProductByIdQuery query,
        CancellationToken cancellationToken)
    {
        var productDto = await context.Products
            .Include(product => product.Inventory)
            .Where(product => product.Id == query.Id)
            .Select(product => new ProductDto(
                product.Id,
                new CategoryDto(product.CategoryId, product.Category!.Name, product.Category.Description),
                product.Name,
                product.Description,
                product.Price.Value,
                product.CreatedAt,
                product.Sku.Value,
                product.Inventory!.Available))
            .FirstOrDefaultAsync(cancellationToken);

        return productDto is null
            ? Result.Failure<ProductDto>(ProductErrors.NotFound(query.Id))
            : Result.Success(productDto);
    }
}
