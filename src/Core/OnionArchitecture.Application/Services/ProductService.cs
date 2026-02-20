using OnionArchitecture.Application.DTOs;
using OnionArchitecture.Application.Interfaces;
using OnionArchitecture.Domain.Entities;
using OnionArchitecture.Domain.Exceptions;

namespace OnionArchitecture.Application.Services;

/// <summary>
/// Application service implementing Product use cases.
///
/// ONION ARCHITECTURE - APPLICATION LAYER
/// ═══════════════════════════════════════
/// Application Services orchestrate domain objects and
/// coordinate with repositories to fulfill use cases.
///
/// Dependencies:
/// - IProductRepository (interface in same layer)
/// - Domain entities (from inner layer)
/// </summary>
public class ProductService : IProductService
{
    private readonly IProductRepository _productRepository;

    public ProductService(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public async Task<ProductResponse> GetProductAsync(Guid id)
    {
        var product = await _productRepository.GetByIdAsync(id)
            ?? throw new EntityNotFoundException(nameof(Product), id);

        return MapToResponse(product);
    }

    public async Task<IEnumerable<ProductResponse>> GetAllProductsAsync()
    {
        var products = await _productRepository.GetAllAsync();
        return products.Select(MapToResponse);
    }

    public async Task<ProductResponse> CreateProductAsync(CreateProductRequest request)
    {
        var product = new Product(
            Guid.NewGuid(),
            request.Name,
            request.Price,
            request.InitialStock
        );

        await _productRepository.AddAsync(product);

        return MapToResponse(product);
    }

    public async Task<ProductResponse> UpdateStockAsync(Guid id, int quantityChange)
    {
        var product = await _productRepository.GetByIdAsync(id)
            ?? throw new EntityNotFoundException(nameof(Product), id);

        if (quantityChange > 0)
            product.IncreaseStock(quantityChange);
        else if (quantityChange < 0)
            product.DecreaseStock(Math.Abs(quantityChange));

        await _productRepository.UpdateAsync(product);

        return MapToResponse(product);
    }

    public async Task DeleteProductAsync(Guid id)
    {
        _ = await _productRepository.GetByIdAsync(id)
            ?? throw new EntityNotFoundException(nameof(Product), id);

        await _productRepository.DeleteAsync(id);
    }

    private static ProductResponse MapToResponse(Product product)
    {
        return new ProductResponse(
            product.Id,
            product.Name,
            product.Price,
            product.Stock
        );
    }
}
