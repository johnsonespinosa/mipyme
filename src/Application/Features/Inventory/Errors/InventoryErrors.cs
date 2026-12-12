using SharedKernel;

namespace Application.Features.Inventory.Errors;

public static class InventoryErrors
{
    public static readonly Error NotFound = Error.NotFound(
        "Inventory.NotFound",
        "El inventario no existe para este producto.");

    public static readonly Error ProductNotFound = Error.NotFound(
        "Inventory.ProductNotFound",
        "El producto no existe.");

    public static readonly Error InsufficientStock = Error.Conflict(
        "Inventory.InsufficientStock",
        "No hay stock suficiente para esta salida.");

    public static readonly Error InvalidQuantity = Error.Validation(
        "Inventory.InvalidQuantity",
        "Cantidad inválida para el tipo de movimiento.");

    public static readonly Error InvalidMovementType = Error.Validation(
        "Inventory.InvalidMovementType",
        "Tipo de movimiento inválido. Use Entry, Exit o Adjustment.");

    public static readonly Error MovementNotFound = Error.NotFound(
        "Inventory.MovementNotFound",
        "El movimiento de inventario no existe.");

    public static readonly Error InvalidDateRange = Error.Validation(
        "Inventory.InvalidDateRange",
        "El rango de fechas es inválido: 'from' no puede ser mayor que 'to'.");
}
