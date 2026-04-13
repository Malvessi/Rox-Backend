using System.ComponentModel.DataAnnotations;

namespace StockManager.Application.DTOs;

public record LoginDto(
    [Required, EmailAddress] string Email,
    [Required] string Password
);
