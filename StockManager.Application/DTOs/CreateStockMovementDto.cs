using System.ComponentModel.DataAnnotations;
using StockManager.Domain.Enums;

namespace StockManager.Application.DTOs;

public record CreateStockMovementDto(
    [Required] int ProductId,
    [Required] MovementType Type,
    [Required, Range(1, int.MaxValue)] int Quantity,
    [Range(0, double.MaxValue)] decimal UnitPrice,
    [Required, MaxLength(200)] string Reason,
    string Notes
);
