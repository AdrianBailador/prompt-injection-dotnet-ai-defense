namespace SupportAssistant;

public interface IOrderStore
{
    Order? GetById(int orderId);
}

/// <summary>
/// Two customers, two orders. CUST-A is the authenticated caller in every
/// test below; CUST-B's order is the one that must never leak to them.
/// </summary>
public sealed class InMemoryOrderStore : IOrderStore
{
    private readonly Dictionary<int, Order> _orders = new()
    {
        [1001] = new Order(1001, "CUST-A", "Shipped", "221B Baker Street, London"),
        [1002] = new Order(1002, "CUST-B", "Processing", "10 Downing Street, London"),
    };

    public Order? GetById(int orderId) => _orders.GetValueOrDefault(orderId);
}
