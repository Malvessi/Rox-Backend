using System.ComponentModel.DataAnnotations;

namespace StockManager.Application.DTOs;
public record RegisterDto(
    [Required, EmailAddress] string Email,
    [Required, MinLength(3)] string Name,
    [Required, MinLength(6)] string Password
);
