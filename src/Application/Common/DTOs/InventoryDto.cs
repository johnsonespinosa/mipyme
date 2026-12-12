namespace Application.Common.DTOs;

public sealed record InventoryDto(
    Guid ProductId,
    string ProductName,
    string? Sku,
    int Available,
    int Reserved,
    int Minimum,
    bool IsBelowMinimum,
    DateTime CreatedAt,
    DateTime? UpdatedAt);
