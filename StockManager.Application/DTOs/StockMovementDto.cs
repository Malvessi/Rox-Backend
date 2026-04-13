using StockManager.Domain.Enums;

namespace StockManager.Application.DTOs;
public record StockMovementDto(
    int Id,
    int ProductId,
    string ProductName,
    string ProductSKU,
    MovementType Type,
    string TypeLabel,
    int Quantity,
    decimal UnitPrice,
    string Reason,
    string Notes,
    DateTime CreatedAt
);
