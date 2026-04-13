namespace StockManager.Application.DTOs;

public record ProductDto(
    int Id,
    string Name,
    string Description,
    string SKU,
    decimal Price,
    int Quantity,
    int MinQuantity,
    string Category,
    string ImageUrl,
    bool IsActive,
    bool LowStock,
    DateTime CreatedAt
);
