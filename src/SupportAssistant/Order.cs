namespace SupportAssistant;

public sealed record Order(int OrderId, string CustomerId, string Status, string ShippingAddress);
