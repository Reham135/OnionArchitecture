using OnionArchitecture.Domain.Entities;

namespace OnionArchitecture.Application.Interfaces;

/// <summary>
/// Repository interface for Order persistence.
///
/// In Onion Architecture, this interface is part of the Core
/// (Application layer), not Infrastructure.
/// </summary>
public interface IOrderRepository
{
    Task<Order?> GetByIdAsync(Guid id);
    Task<IEnumerable<Order>> GetAllAsync();
    Task<IEnumerable<Order>> GetByProductIdAsync(Guid productId);
    Task AddAsync(Order order);
    Task UpdateAsync(Order order);
}
