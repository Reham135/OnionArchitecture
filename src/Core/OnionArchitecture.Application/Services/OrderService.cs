using OnionArchitecture.Application.DTOs;
using OnionArchitecture.Application.Interfaces;
using OnionArchitecture.Domain.Entities;
using OnionArchitecture.Domain.Exceptions;

namespace OnionArchitecture.Application.Services;

/// <summary>
/// Application service implementing Order use cases.
///
/// Coordinates between Order and Product entities
/// to fulfill business operations.
/// </summary>
public class OrderService : IOrderService
{
    private readonly IOrderRepository _orderRepository;
    private readonly IProductRepository _productRepository;

    public OrderService(
        IOrderRepository orderRepository,
        IProductRepository productRepository)
    {
        _orderRepository = orderRepository;
        _productRepository = productRepository;
    }

    public async Task<OrderResponse> GetOrderAsync(Guid id)
    {
        var order = await _orderRepository.GetByIdAsync(id)
            ?? throw new EntityNotFoundException(nameof(Order), id);

        return MapToResponse(order);
    }

    public async Task<IEnumerable<OrderResponse>> GetAllOrdersAsync()
    {
        var orders = await _orderRepository.GetAllAsync();
        return orders.Select(MapToResponse);
    }

    public async Task<OrderResponse> CreateOrderAsync(CreateOrderRequest request)
    {
        var product = await _productRepository.GetByIdAsync(request.ProductId)
            ?? throw new EntityNotFoundException(nameof(Product), request.ProductId);

        if (product.Stock < request.Quantity)
            throw new DomainException(
                $"Insufficient stock for product {product.Name}. " +
                $"Available: {product.Stock}, Requested: {request.Quantity}");

        var order = new Order(
            Guid.NewGuid(),
            request.ProductId,
            request.Quantity,
            product.Price
        );

        product.DecreaseStock(request.Quantity);

        await _productRepository.UpdateAsync(product);
        await _orderRepository.AddAsync(order);

        return MapToResponse(order);
    }

    public async Task<OrderResponse> ConfirmOrderAsync(Guid id)
    {
        var order = await _orderRepository.GetByIdAsync(id)
            ?? throw new EntityNotFoundException(nameof(Order), id);

        order.Confirm();
        await _orderRepository.UpdateAsync(order);

        return MapToResponse(order);
    }

    public async Task<OrderResponse> CancelOrderAsync(Guid id)
    {
        var order = await _orderRepository.GetByIdAsync(id)
            ?? throw new EntityNotFoundException(nameof(Order), id);

        var product = await _productRepository.GetByIdAsync(order.ProductId);
        if (product != null)
        {
            product.IncreaseStock(order.Quantity);
            await _productRepository.UpdateAsync(product);
        }

        order.Cancel();
        await _orderRepository.UpdateAsync(order);

        return MapToResponse(order);
    }

    public async Task<OrderResponse> ShipOrderAsync(Guid id)
    {
        var order = await _orderRepository.GetByIdAsync(id)
            ?? throw new EntityNotFoundException(nameof(Order), id);

        order.Ship();
        await _orderRepository.UpdateAsync(order);

        return MapToResponse(order);
    }

    private static OrderResponse MapToResponse(Order order)
    {
        return new OrderResponse(
            order.Id,
            order.ProductId,
            order.Quantity,
            order.TotalPrice,
            order.Status.ToString(),
            order.CreatedAt
        );
    }
}
