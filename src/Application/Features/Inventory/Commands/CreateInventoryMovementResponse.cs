namespace Application.Features.Inventory.Commands;

/// <summary>
/// Resultado de registrar un movimiento de inventario.
/// </summary>
/// <param name="MovementId">Identificador del movimiento creado.</param>
/// <param name="ProductId">Identificador del producto afectado.</param>
/// <param name="Type">Tipo de movimiento: Entry, Exit o Adjustment.</param>
/// <param name="Quantity">
/// Cantidad del movimiento. Positiva para Entry, positiva para Exit
/// (indica cuánto salió), y signed para Adjustment (positivo=aumento, negativo=reducción).
/// </param>
/// <param name="AvailableAfter">Stock disponible luego de aplicar el movimiento.</param>
/// <param name="CreatedAt">Fecha UTC de creación del movimiento.</param>
public sealed record CreateInventoryMovementResponse(
    Guid MovementId,
    Guid ProductId,
    string Type,
    int Quantity,
    int AvailableAfter,
    DateTime CreatedAt);
