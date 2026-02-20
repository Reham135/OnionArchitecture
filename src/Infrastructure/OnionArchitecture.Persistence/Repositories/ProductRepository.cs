using Microsoft.EntityFrameworkCore;
using OnionArchitecture.Application.Interfaces;
using OnionArchitecture.Domain.Entities;
using OnionArchitecture.Persistence.Context;

namespace OnionArchitecture.Persistence.Repositories;

/// <summary>
/// EF Core implementation of IProductRepository.
///
/// ONION ARCHITECTURE - INFRASTRUCTURE LAYER
/// ══════════════════════════════════════════
/// This class implements an interface from the Application layer.
///
/// ┌─────────────────────────────────────────────────────────┐
/// │  COMPARISON:                                            │
/// │                                                         │
/// │  HEXAGONAL: Called "Secondary Adapter" / "Driven Adapter"│
/// │             Implements interface from DOMAIN layer      │
/// │                                                         │
/// │  ONION:     Just called "Repository"                    │
/// │             Implements interface from APPLICATION layer │
/// └─────────────────────────────────────────────────────────┘
/// </summary>
public class ProductRepository : IProductRepository
{
    private readonly AppDbContext _context;

    public ProductRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Product?> GetByIdAsync(Guid id)
    {
        return await _context.Products.FindAsync(id);
    }

    public async Task<IEnumerable<Product>> GetAllAsync()
    {
        return await _context.Products.ToListAsync();
    }

    public async Task AddAsync(Product product)
    {
        await _context.Products.AddAsync(product);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Product product)
    {
        _context.Products.Update(product);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Guid id)
    {
        var product = await _context.Products.FindAsync(id);
        if (product != null)
        {
            _context.Products.Remove(product);
            await _context.SaveChangesAsync();
        }
    }
}
