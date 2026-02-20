using OnionArchitecture.Application.DTOs;

namespace OnionArchitecture.Application.Interfaces;

/// <summary>
/// Service interface for Product operations.
///
/// ONION ARCHITECTURE - APPLICATION LAYER
/// ═══════════════════════════════════════
/// Service interfaces define the use cases of the application.
///
/// ┌─────────────────────────────────────────────────────────┐
/// │  COMPARISON:                                            │
/// │                                                         │
/// │  HEXAGONAL: Called "Primary Port" / "Driving Port"      │
/// │             Lives in Application layer                  │
/// │                                                         │
/// │  ONION:     Just called "Service Interface"             │
/// │             Also lives in Application layer             │
/// │                                                         │
/// │  (Same location, different terminology)                 │
/// └─────────────────────────────────────────────────────────┘
/// </summary>
public interface IProductService
{
    Task<ProductResponse> GetProductAsync(Guid id);
    Task<IEnumerable<ProductResponse>> GetAllProductsAsync();
    Task<ProductResponse> CreateProductAsync(CreateProductRequest request);
    Task<ProductResponse> UpdateStockAsync(Guid id, int quantityChange);
    Task DeleteProductAsync(Guid id);
}
