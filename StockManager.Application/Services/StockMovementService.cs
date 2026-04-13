using StockManager.Application.DTOs;
using StockManager.Application.Interfaces;
using StockManager.Domain.Entities;
using StockManager.Domain.Enums;

namespace StockManager.Application.Services;

public class StockMovementService : IStockMovementService
{
    private readonly IStockMovementRepository _movementRepo;
    private readonly IProductRepository _productRepo;

    public StockMovementService(IStockMovementRepository movementRepo, IProductRepository productRepo)
    {
        _movementRepo = movementRepo;
        _productRepo = productRepo;
    }

    public async Task<IEnumerable<StockMovementDto>> GetAllAsync(string? userId = null)
    {
        var movements = await _movementRepo.GetAllAsync(userId);
        return movements.Select(MapToDto);
    }

    public async Task<IEnumerable<StockMovementDto>> GetByProductIdAsync(int productId)
    {
        var movements = await _movementRepo.GetByProductIdAsync(productId);
        return movements.Select(MapToDto);
    }

    public async Task<StockMovementDto> CreateAsync(CreateStockMovementDto dto, string userId)
    {
        var product = await _productRepo.GetByIdAsync(dto.ProductId)
            ?? throw new KeyNotFoundException($"Produto {dto.ProductId} não encontrado.");

        if (dto.Type == MovementType.Exit || dto.Type == MovementType.Adjustment)
        {
            if (product.Quantity < dto.Quantity)
                throw new InvalidOperationException(
                    $"Estoque insuficiente. Disponível: {product.Quantity}, Solicitado: {dto.Quantity}");
            product.Quantity -= dto.Quantity;
        }
        else
        {
            product.Quantity += dto.Quantity;
        }

        product.UpdatedAt = DateTime.UtcNow;
        await _productRepo.UpdateAsync(product);

        var movement = new StockMovement
        {
            ProductId = dto.ProductId,
            Type = dto.Type,
            Quantity = dto.Quantity,
            UnitPrice = dto.UnitPrice,
            Reason = dto.Reason,
            Notes = dto.Notes,
            UserId = userId
        };

        var created = await _movementRepo.CreateAsync(movement);
        created.Product = product;
        return MapToDto(created);
    }

    private static StockMovementDto MapToDto(StockMovement m) => new(
        m.Id, m.ProductId,
        m.Product?.Name ?? string.Empty,
        m.Product?.SKU ?? string.Empty,
        m.Type,
        m.Type switch
        {
            MovementType.Entry => "Entrada",
            MovementType.Exit => "Saída",
            MovementType.Adjustment => "Ajuste",
            MovementType.Return => "Devolução",
            _ => m.Type.ToString()
        },
        m.Quantity, m.UnitPrice, m.Reason, m.Notes, m.CreatedAt
    );
}
