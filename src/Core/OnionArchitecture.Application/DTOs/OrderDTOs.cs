namespace OnionArchitecture.Application.DTOs;

/// <summary>
/// DTO for creating a new order.
/// </summary>
public record CreateOrderRequest(
    Guid ProductId,
    int Quantity
);

/// <summary>
/// DTO for order response.
/// </summary>
public record OrderResponse(
    Guid Id,
    Guid ProductId,
    int Quantity,
    decimal TotalPrice,
    string Status,
    DateTime CreatedAt
);
