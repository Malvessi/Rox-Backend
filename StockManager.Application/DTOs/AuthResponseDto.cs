namespace StockManager.Application.DTOs;

public record AuthResponseDto(
    string Token,
    string Email,
    string Name,
    DateTime ExpiresAt
);
