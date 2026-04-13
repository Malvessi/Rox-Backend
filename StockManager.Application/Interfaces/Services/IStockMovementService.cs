using StockManager.Application.DTOs;

namespace StockManager.Application.Interfaces;

public interface IStockMovementService
{
    Task<IEnumerable<StockMovementDto>> GetAllAsync(string? userId = null);
    Task<IEnumerable<StockMovementDto>> GetByProductIdAsync(int productId);
    Task<StockMovementDto> CreateAsync(CreateStockMovementDto dto, string userId);
}
