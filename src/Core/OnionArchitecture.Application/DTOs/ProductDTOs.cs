namespace OnionArchitecture.Application.DTOs;

/// <summary>
/// DTO for creating a new product.
/// </summary>
public record CreateProductRequest(
    string Name,
    decimal Price,
    int InitialStock
);

/// <summary>
/// DTO for product response.
/// </summary>
public record ProductResponse(
    Guid Id,
    string Name,
    decimal Price,
    int Stock
);

/// <summary>
/// DTO for stock update request.
/// </summary>
public record UpdateStockRequest(int QuantityChange);
