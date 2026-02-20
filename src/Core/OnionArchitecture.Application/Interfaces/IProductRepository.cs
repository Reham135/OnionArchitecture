using OnionArchitecture.Domain.Entities;

namespace OnionArchitecture.Application.Interfaces;

/// <summary>
/// Repository interface for Product persistence.
///
/// ONION ARCHITECTURE - APPLICATION LAYER
/// ═══════════════════════════════════════
/// In Onion Architecture, ALL interfaces live in the Application layer.
///
/// ┌─────────────────────────────────────────────────────────┐
/// │  KEY DIFFERENCE FROM HEXAGONAL:                         │
/// │                                                         │
/// │  HEXAGONAL: IProductRepository is in DOMAIN layer       │
/// │             (called "Secondary Port" / "Driven Port")   │
/// │                                                         │
/// │  ONION:     IProductRepository is in APPLICATION layer  │
/// │             (just called "Interface")                   │
/// └─────────────────────────────────────────────────────────┘
///
/// The Application layer defines what the application needs,
/// and Infrastructure layer provides the implementation.
/// </summary>
public interface IProductRepository
{
    Task<Product?> GetByIdAsync(Guid id);
    Task<IEnumerable<Product>> GetAllAsync();
    Task AddAsync(Product product);
    Task UpdateAsync(Product product);
    Task DeleteAsync(Guid id);
}
