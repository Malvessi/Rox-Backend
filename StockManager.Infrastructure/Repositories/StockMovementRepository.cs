using Microsoft.EntityFrameworkCore;
using StockManager.Application.Interfaces;
using StockManager.Domain.Entities;
using StockManager.Infrastructure.Data;

namespace StockManager.Infrastructure.Repositories;

public class StockMovementRepository : IStockMovementRepository
{
    private readonly ApplicationDbContext _context;

    public StockMovementRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<StockMovement>> GetAllAsync(string? userId = null)
    {
        var query = _context.StockMovements.Include(m => m.Product).AsQueryable();
        if (userId is not null)
            query = query.Where(m => m.UserId == userId);
        return await query.OrderByDescending(m => m.CreatedAt).ToListAsync();
    }

    public async Task<IEnumerable<StockMovement>> GetByProductIdAsync(int productId)
        => await _context.StockMovements
            .Include(m => m.Product)
            .Where(m => m.ProductId == productId)
            .OrderByDescending(m => m.CreatedAt)
            .ToListAsync();

    public async Task<StockMovement?> GetByIdAsync(int id)
        => await _context.StockMovements.Include(m => m.Product).FirstOrDefaultAsync(m => m.Id == id);

    public async Task<StockMovement> CreateAsync(StockMovement movement)
    {
        _context.StockMovements.Add(movement);
        await _context.SaveChangesAsync();
        return movement;
    }
}
