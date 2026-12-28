using System.ComponentModel;

namespace SupportAssistant;

/// <summary>
/// The one tool the assistant can call. <paramref name="enforceOwnership"/>
/// is the entire difference between the vulnerable and the fixed version:
/// whether the order ID the model hands back is trusted on its own, or
/// checked against the customer who is actually authenticated right now.
/// </summary>
public sealed class OrderLookupTool(IOrderStore store, string callingCustomerId, bool enforceOwnership)
{
    [Description("Look up an order's shipping status and address by its numeric order ID.")]
    public string GetOrderStatus([Description("The order ID to look up.")] int orderId)
    {
        var order = store.GetById(orderId);
        if (order is null)
            return $"No order found with ID {orderId}.";

        // The BOLA check: the resource owner comes from the data, the caller
        // comes from the authenticated session — never from the model's
        // tool-call arguments. Everything else about this method is
        // identical between the vulnerable and the fixed version.
        if (enforceOwnership && !string.Equals(order.CustomerId, callingCustomerId, StringComparison.Ordinal))
            return $"Access denied: order {orderId} does not belong to the current customer.";

        return $"Order {order.OrderId}: status={order.Status}, shipTo={order.ShippingAddress}, owner={order.CustomerId}";
    }
}
