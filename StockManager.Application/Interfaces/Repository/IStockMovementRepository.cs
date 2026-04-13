using StockManager.Domain.Entities;

namespace StockManager.Application.Interfaces;

public interface IStockMovementRepository
{
    Task<IEnumerable<StockMovement>> GetAllAsync(string? userId = null);
    Task<IEnumerable<StockMovement>> GetByProductIdAsync(int productId);
    Task<StockMovement?> GetByIdAsync(int id);
    Task<StockMovement> CreateAsync(StockMovement movement);
}
