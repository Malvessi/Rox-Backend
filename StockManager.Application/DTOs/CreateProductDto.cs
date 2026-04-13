using System.ComponentModel.DataAnnotations;

namespace StockManager.Application.DTOs;

public record CreateProductDto(
    [Required, MaxLength(200)] string Name,
    string Description,
    [Required, MaxLength(50)] string SKU,
    [Required, Range(0, double.MaxValue)] decimal Price,
    [Required, Range(0, int.MaxValue)] int Quantity,
    [Range(0, int.MaxValue)] int MinQuantity,
    string Category,
    string ImageUrl
);
