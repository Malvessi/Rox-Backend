using System.ComponentModel.DataAnnotations;

namespace StockManager.Application.DTOs;

public record UpdateProductDto(
    [MaxLength(200)] string? Name,
    string? Description,
    decimal? Price,
    int? MinQuantity,
    string? Category,
    string? ImageUrl,
    bool? IsActive
);
