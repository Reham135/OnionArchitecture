namespace OnionArchitecture.Domain.Entities;

/// <summary>
/// Product entity - Core domain model.
///
/// ONION ARCHITECTURE - DOMAIN LAYER
/// ══════════════════════════════════
/// This entity is at the CENTER of the onion.
/// It contains business rules and behavior.
/// It knows nothing about databases, HTTP, or external concerns.
/// </summary>
public class Product
{
    public Guid Id { get; private set; }
    public string Name { get; private set; }
    public decimal Price { get; private set; }
    public int Stock { get; private set; }

    private Product() { Name = string.Empty; }

    public Product(Guid id, string name, decimal price, int stock)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Product name cannot be empty", nameof(name));
        if (price < 0)
            throw new ArgumentException("Price cannot be negative", nameof(price));
        if (stock < 0)
            throw new ArgumentException("Stock cannot be negative", nameof(stock));

        Id = id;
        Name = name;
        Price = price;
        Stock = stock;
    }

    /// <summary>
    /// Domain behavior - decrease stock when ordering.
    /// </summary>
    public void DecreaseStock(int quantity)
    {
        if (quantity <= 0)
            throw new ArgumentException("Quantity must be positive", nameof(quantity));
        if (Stock < quantity)
            throw new InvalidOperationException(
                $"Insufficient stock. Available: {Stock}, Requested: {quantity}");

        Stock -= quantity;
    }

    /// <summary>
    /// Domain behavior - increase stock (e.g., order cancellation).
    /// </summary>
    public void IncreaseStock(int quantity)
    {
        if (quantity <= 0)
            throw new ArgumentException("Quantity must be positive", nameof(quantity));

        Stock += quantity;
    }

    /// <summary>
    /// Domain behavior - update price.
    /// </summary>
    public void UpdatePrice(decimal newPrice)
    {
        if (newPrice < 0)
            throw new ArgumentException("Price cannot be negative", nameof(newPrice));

        Price = newPrice;
    }
}
