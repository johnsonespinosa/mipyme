using Application.Common.Data;
using Application.Common.DTOs;
using Application.Common.Messaging;
using Application.Features.Categories.Errors;
using Application.Features.Products.Errors;
using Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using SharedKernel;

namespace Application.Features.Products.Commands;

public sealed record UpdateProductCommand(
    Guid Id,
    Guid CategoryId,
    string Name,
    string Description,
    decimal Price
) : ICommand<ProductDto>;

internal sealed class UpdateProductCommandHandler(IApplicationDbContext context)
    : ICommandHandler<UpdateProductCommand, ProductDto>
{
    public async Task<Result<ProductDto>> Handle(
        UpdateProductCommand command,
        CancellationToken cancellationToken)
    {
        var product = await context.Products
            .Include(p => p.Inventory)
            .FirstOrDefaultAsync(p => p.Id == command.Id, cancellationToken);

        if (product is null)
        {
            return Result.Failure<ProductDto>(ProductErrors.NotFound(command.Id));
        }

        var category = await context.Categories.FindAsync(
            [command.CategoryId], cancellationToken);

        if (category is null)
        {
            return Result.Failure<ProductDto>(CategoryErrors.NotFound(command.CategoryId));
        }

        product.Update(command.Name, command.Description, new Money(command.Price));

        await context.SaveChangesAsync(cancellationToken);

        return Result.Success(new ProductDto(
            product.Id,
            new CategoryDto(category.Id, category.Name, category.Description),
            product.Name,
            product.Description,
            product.Price.Value,
            product.CreatedAt,
            product.Sku.Value,
            product.Inventory?.Available ?? 0));
    }
}