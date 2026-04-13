using StockManager.Application.DTOs;
using StockManager.Application.Interfaces;
using StockManager.Domain.Entities;

namespace StockManager.Application.Services;

public class ProductService : IProductService
{
    private readonly IProductRepository _repository;

    public ProductService(IProductRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<ProductDto>> GetAllAsync(string userId)
    {
        var products = await _repository.GetAllAsync(userId);
        return products.Select(MapToDto);
    }

    public async Task<ProductDto?> GetByIdAsync(int id)
    {
        var product = await _repository.GetByIdAsync(id);
        return product is null ? null : MapToDto(product);
    }

    public async Task<ProductDto> CreateAsync(CreateProductDto dto, string userId)
    {
        var existing = await _repository.GetBySKUAsync(dto.SKU);
        if (existing is not null)
            throw new InvalidOperationException($"Produto com SKU '{dto.SKU}' já existe.");

        var product = new Product
        {
            Name = dto.Name,
            Description = dto.Description,
            SKU = dto.SKU,
            Price = dto.Price,
            Quantity = dto.Quantity,
            MinQuantity = dto.MinQuantity,
            Category = dto.Category,
            ImageUrl = dto.ImageUrl,
            UserId = userId
        };

        var created = await _repository.CreateAsync(product);
        return MapToDto(created);
    }

    public async Task<ProductDto> UpdateAsync(int id, UpdateProductDto dto)
    {
        var product = await _repository.GetByIdAsync(id)
            ?? throw new KeyNotFoundException($"Produto {id} não encontrado.");

        if (dto.Name is not null) product.Name = dto.Name;
        if (dto.Description is not null) product.Description = dto.Description;
        if (dto.Price.HasValue) product.Price = dto.Price.Value;
        if (dto.MinQuantity.HasValue) product.MinQuantity = dto.MinQuantity.Value;
        if (dto.Category is not null) product.Category = dto.Category;
        if (dto.ImageUrl is not null) product.ImageUrl = dto.ImageUrl;
        if (dto.IsActive.HasValue) product.IsActive = dto.IsActive.Value;
        product.UpdatedAt = DateTime.UtcNow;

        var updated = await _repository.UpdateAsync(product);
        return MapToDto(updated);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        if (!await _repository.ExistsAsync(id))
            throw new KeyNotFoundException($"Produto {id} não encontrado.");
        return await _repository.DeleteAsync(id);
    }

    private static ProductDto MapToDto(Product p) => new(
        p.Id, p.Name, p.Description, p.SKU, p.Price,
        p.Quantity, p.MinQuantity, p.Category, p.ImageUrl, p.IsActive,
        p.Quantity <= p.MinQuantity && p.MinQuantity > 0,
        p.CreatedAt
    );
}
