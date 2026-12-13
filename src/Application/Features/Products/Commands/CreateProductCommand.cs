using Application.Common.Data;
using Application.Common.Messaging;
using Application.Features.Categories.Errors;
using Application.Features.Products.Errors;
using Domain.Entities;
using Domain.Events;
using Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using SharedKernel;

namespace Application.Features.Products.Commands;

public record CreateProductCommand(
    Guid CategoryId,
    string Name,
    string Description,
    decimal Price,
    string? Sku) : ICommand<Guid>;

internal sealed class CreateProductCommandHandler(IApplicationDbContext context) : ICommandHandler<CreateProductCommand, Guid>
{
    public async Task<Result<Guid>> Handle(CreateProductCommand command, CancellationToken cancellationToken)
    {
        // 1. Validar categoryId (evita 500 por FK violation)
        var categoryExists = await context.Categories
            .AnyAsync(c => c.Id == command.CategoryId, cancellationToken);

        if (!categoryExists)
        {
            return Result.Failure<Guid>(CategoryErrors.NotFound(command.CategoryId));
        }

        // 2. Validar SKU único (evita 500 por unique index violation)
        var skuExists = await context.Products
            .AnyAsync(p => p.Sku.Value == command.Sku, cancellationToken);

        if (skuExists)
        {
            return Result.Failure<Guid>(ProductErrors.SkuAlreadyExists(command.Sku!));
        }

        // 3. Crear producto (el validador ya validó Name, Price, Sku format)
        var product = Product.Create(
            command.CategoryId,
            command.Name,
            command.Description,
            new Money(command.Price),
            new Sku(command.Sku!));

        product.Raise(new ProductCreatedDomainEvent(product.Id));

        // 4. Crear inventory
        await context.Products.AddAsync(product, cancellationToken);

        var inventory = Domain.Entities.Inventory.Create(product.Id, initialAvailable: 0, minimum: 0);
        await context.Inventories.AddAsync(inventory, cancellationToken);

        // 5. Persistir
        await context.SaveChangesAsync(cancellationToken);

        return Result.Success(product.Id);
    }
}