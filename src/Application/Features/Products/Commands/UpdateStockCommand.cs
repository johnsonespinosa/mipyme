using Application.Common.Data;
using Application.Common.Messaging;
using Application.Features.Products.Errors;
using Domain.Entities;
using Domain.Enums;
using Microsoft.EntityFrameworkCore;
using SharedKernel;

namespace Application.Features.Products.Commands;

public record UpdateStockCommand(Guid ProductId, int Quantity) : ICommand;

internal sealed class UpdateStockCommandHandler(IApplicationDbContext context) : ICommandHandler<UpdateStockCommand>
{
    public async Task<Result> Handle(UpdateStockCommand command, CancellationToken cancellationToken)
    {
        if (command.Quantity == 0)
        {
            return Result.Failure(ProductErrors.InvalidQuantity);
        }

        var product = await context.Products
            .FirstOrDefaultAsync(p => p.Id == command.ProductId, cancellationToken);

        if (product is null)
        {
            return Result.Failure(ProductErrors.NotFound(command.ProductId));
        }

        var inventory = await context.Inventories
            .FirstOrDefaultAsync(i => i.ProductId == command.ProductId, cancellationToken);
        if (inventory is null)
        {
            return Result.Failure(ProductErrors.InventoryNotFound(command.ProductId));
        }

        var userId = Guid.Empty; // TODO(US-40): obtener de ICurrentUserService

        if (command.Quantity > 0)
        {
            inventory.RegisterEntry(command.Quantity, "Manual entry via UpdateStock", userId);

            context.InventoryMovements.Add(
                InventoryMovement.Create(
                    inventory.Id,
                    product.Id,
                    InventoryMovementType.Entry,
                    command.Quantity,
                    "Manual entry via UpdateStock",
                    userId));
        }
        else
        {
            var absoluteQty = -command.Quantity;

            if (inventory.Available < absoluteQty)
            {
                return Result.Failure(ProductErrors.InsufficientStock(inventory.Available, absoluteQty));
            }

            inventory.RegisterExit(absoluteQty, "Manual exit via UpdateStock", userId);

            context.InventoryMovements.Add(
                InventoryMovement.Create(
                    inventory.Id,
                    product.Id,
                    InventoryMovementType.Exit,
                    absoluteQty,
                    "Manual exit via UpdateStock",
                    userId));
        }

        await context.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
