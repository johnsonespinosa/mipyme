using Application.Common.Authentication;
using Application.Common.Data;
using Application.Common.Messaging;
using Application.Features.Inventory.Errors;
using Domain.Entities;
using Domain.Enums;
using Microsoft.EntityFrameworkCore;
using SharedKernel;

namespace Application.Features.Inventory.Commands;

public sealed record CreateInventoryMovementCommand(
    Guid ProductId,
    string Type,
    int Quantity,
    string Reason) : ICommand<CreateInventoryMovementResponse>;

internal sealed class CreateInventoryMovementCommandHandler(
    IApplicationDbContext context,
    IUserContext userContext)
    : ICommandHandler<CreateInventoryMovementCommand, CreateInventoryMovementResponse>
{
    public async Task<Result<CreateInventoryMovementResponse>> Handle(
        CreateInventoryMovementCommand command,
        CancellationToken cancellationToken)
    {
        if (!Enum.TryParse<InventoryMovementType>(command.Type, ignoreCase: true, out var movementType) ||
            !Enum.IsDefined(movementType))
        {
            return Result.Failure<CreateInventoryMovementResponse>(InventoryErrors.InvalidMovementType);
        }

        var quantityError = ValidateQuantity(movementType, command.Quantity);
        if (quantityError is not null)
        {
            return Result.Failure<CreateInventoryMovementResponse>(quantityError);
        }

        var product = await context.Products
            .FirstOrDefaultAsync(product => product.Id == command.ProductId, cancellationToken);

        if (product is null)
        {
            return Result.Failure<CreateInventoryMovementResponse>(InventoryErrors.ProductNotFound);
        }

        var inventory = await context.Inventories
            .FirstOrDefaultAsync(inventory => inventory.ProductId == command.ProductId, cancellationToken);

        if (inventory is null)
        {
            return Result.Failure<CreateInventoryMovementResponse>(InventoryErrors.NotFound);
        }

        var userId = userContext.UserId;

        switch (movementType)
        {
            case InventoryMovementType.Entry:
                inventory.RegisterEntry(command.Quantity, command.Reason, userId);
                break;

            case InventoryMovementType.Exit:
                if (inventory.Available < command.Quantity)
                {
                    return Result.Failure<CreateInventoryMovementResponse>(InventoryErrors.InsufficientStock);
                }

                inventory.RegisterExit(command.Quantity, command.Reason, userId);
                break;

            case InventoryMovementType.Adjustment:
                if (inventory.Available + command.Quantity < 0)
                {
                    return Result.Failure<CreateInventoryMovementResponse>(InventoryErrors.InsufficientStock);
                }

                inventory.RegisterAdjustment(command.Quantity, command.Reason, userId);
                break;

            default:
                return Result.Failure<CreateInventoryMovementResponse>(InventoryErrors.InvalidMovementType);
        }

        var movement = InventoryMovement.Create(
            inventory.Id,
            product.Id,
            movementType,
            command.Quantity,
            command.Reason,
            userId);

        context.InventoryMovements.Add(movement);

        await context.SaveChangesAsync(cancellationToken);

        return Result.Success(new CreateInventoryMovementResponse(
            movement.Id,
            product.Id,
            movement.Type.ToString(),
            movement.Quantity,
            inventory.Available,
            movement.CreatedAt));
    }

    private static Error? ValidateQuantity(InventoryMovementType type, int quantity) =>
        type switch
        {
            InventoryMovementType.Entry or InventoryMovementType.Exit when quantity <= 0 =>
                InventoryErrors.InvalidQuantity,
            InventoryMovementType.Adjustment when quantity == 0 =>
                InventoryErrors.InvalidQuantity,
            _ => null
        };
}
