using OnionArchitecture.Application.DTOs;

namespace OnionArchitecture.Application.Interfaces;

/// <summary>
/// Service interface for Order operations (use cases).
/// </summary>
public interface IOrderService
{
    Task<OrderResponse> GetOrderAsync(Guid id);
    Task<IEnumerable<OrderResponse>> GetAllOrdersAsync();
    Task<OrderResponse> CreateOrderAsync(CreateOrderRequest request);
    Task<OrderResponse> ConfirmOrderAsync(Guid id);
    Task<OrderResponse> CancelOrderAsync(Guid id);
    Task<OrderResponse> ShipOrderAsync(Guid id);
}
