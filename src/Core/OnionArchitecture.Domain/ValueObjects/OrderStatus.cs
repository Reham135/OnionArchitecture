namespace OnionArchitecture.Domain.ValueObjects;

/// <summary>
/// Value object representing order status.
/// Value objects are immutable and compared by value.
/// </summary>
public enum OrderStatus
{
    Pending = 0,
    Confirmed = 1,
    Shipped = 2,
    Cancelled = 3
}
