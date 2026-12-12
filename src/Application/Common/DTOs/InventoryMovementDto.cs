namespace Application.Common.DTOs;

public sealed record InventoryMovementDto(
    Guid Id,
    Guid ProductId,
    string ProductName,
    string Type,
    int Quantity,
    string Reason,
    Guid UserId,
    DateTime CreatedAt);
