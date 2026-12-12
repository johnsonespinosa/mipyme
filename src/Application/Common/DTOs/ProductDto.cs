namespace Application.Common.DTOs;

public record ProductDto(
    Guid Id,
    CategoryDto Category,
    string Name,
    string Description,
    decimal Price,
    DateTime CreatedAt,
    string? Sku,
    int Stock);