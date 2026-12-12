using Domain.Enums;
using SharedKernel;

namespace Domain.Entities;

public class InventoryMovement : Entity
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public Guid InventoryId { get; private set; }
    public Guid ProductId { get; private set; }
    public InventoryMovementType Type { get; private set; }
    public int Quantity { get; private set; }
    public string Reason { get; private set; } = null!;
    public Guid UserId { get; private set; }
    public DateTime CreatedAt { get; private set; }

    private InventoryMovement() { }

    public static InventoryMovement Create(
        Guid inventoryId,
        Guid productId,
        InventoryMovementType type,
        int quantity,
        string reason,
        Guid userId)
    {
        if (quantity == 0)
        {
            throw new InvalidOperationException("La cantidad no puede ser cero");
        }

        if (type == InventoryMovementType.Exit && quantity < 0)
        {
            throw new InvalidOperationException("La cantidad de una salida debe ser positiva");
        }

        if (type == InventoryMovementType.Entry && quantity < 0)
        {
            throw new InvalidOperationException("La cantidad de una entrada debe ser positiva");
        }

        if (string.IsNullOrWhiteSpace(reason))
        {
            throw new InvalidOperationException("El motivo es obligatorio");
        }

        return new InventoryMovement
        {
            InventoryId = inventoryId,
            ProductId = productId,
            Type = type,
            Quantity = quantity,
            Reason = reason.Trim(),
            UserId = userId,
            CreatedAt = DateTime.UtcNow
        };
    }
}