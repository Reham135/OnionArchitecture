using OnionArchitecture.Domain.ValueObjects;

namespace OnionArchitecture.Domain.Entities;

/// <summary>
/// Order entity - Core domain model with state machine.
///
/// ONION ARCHITECTURE - DOMAIN LAYER
/// ══════════════════════════════════
/// Business rules for order lifecycle are encapsulated here.
/// State transitions: Pending → Confirmed → Shipped
///                    Pending → Cancelled
///                    Confirmed → Cancelled
/// </summary>
public class Order
{
    public Guid Id { get; private set; }
    public Guid ProductId { get; private set; }
    public int Quantity { get; private set; }
    public decimal TotalPrice { get; private set; }
    public OrderStatus Status { get; private set; }
    public DateTime CreatedAt { get; private set; }

    private Order() { }

    public Order(Guid id, Guid productId, int quantity, decimal unitPrice)
    {
        if (quantity <= 0)
            throw new ArgumentException("Quantity must be positive", nameof(quantity));
        if (unitPrice < 0)
            throw new ArgumentException("Unit price cannot be negative", nameof(unitPrice));

        Id = id;
        ProductId = productId;
        Quantity = quantity;
        TotalPrice = quantity * unitPrice;
        Status = OrderStatus.Pending;
        CreatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Confirm a pending order.
    /// </summary>
    public void Confirm()
    {
        if (Status != OrderStatus.Pending)
            throw new InvalidOperationException($"Cannot confirm order in status: {Status}");

        Status = OrderStatus.Confirmed;
    }

    /// <summary>
    /// Cancel an order (cannot cancel if already shipped).
    /// </summary>
    public void Cancel()
    {
        if (Status == OrderStatus.Shipped)
            throw new InvalidOperationException("Cannot cancel a shipped order");

        Status = OrderStatus.Cancelled;
    }

    /// <summary>
    /// Ship a confirmed order.
    /// </summary>
    public void Ship()
    {
        if (Status != OrderStatus.Confirmed)
            throw new InvalidOperationException($"Cannot ship order in status: {Status}");

        Status = OrderStatus.Shipped;
    }
}
