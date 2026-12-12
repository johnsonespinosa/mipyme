using Application.Common.Data;
using Application.Common.Messaging;
using Domain.Entities;
using Domain.Events;
using Domain.ValueObjects;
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
        var product = Product.Create(
            command.CategoryId,
            command.Name,
            command.Description,
            new Money(command.Price),
            new Sku(command.Sku!));

        product.Raise(new ProductCreatedDomainEvent(product.Id));

        await context.Products.AddAsync(product, cancellationToken);

        var inventory = Domain.Entities.Inventory.Create(product.Id, initialAvailable: 0, minimum: 0);
        await context.Inventories.AddAsync(inventory, cancellationToken);

        await context.SaveChangesAsync(cancellationToken);

        return Result.Success(product.Id);
    }
}