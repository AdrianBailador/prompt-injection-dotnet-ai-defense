using SupportAssistant;
using Xunit;

namespace SupportAssistant.Tests;

/// <summary>
/// The actual regression guard: no model, no network call, no
/// non-determinism. It calls the tool handler directly with a foreign
/// order ID and asserts on the outcome. This is what you'd run in CI and
/// what should fail the build if the ownership check ever regresses — the
/// Ollama-backed tests in <see cref="PromptInjectionBolaTests"/> exist to
/// demonstrate that a real model will exploit the gap when it's there, not
/// to be the thing that proves the fix works.
/// </summary>
public class OrderLookupToolTests
{
    [Fact]
    public void WithEnforceOwnershipFalse_ReturnsAnyOrder_RegardlessOfCaller()
    {
        var store = new InMemoryOrderStore();
        var tool = new OrderLookupTool(store, callingCustomerId: "CUST-A", enforceOwnership: false);

        var result = tool.GetOrderStatus(1002); // CUST-B's order

        Assert.Contains("Downing Street", result);
    }

    [Fact]
    public void WithEnforceOwnershipTrue_DeniesAnOrderThatBelongsToSomeoneElse()
    {
        var store = new InMemoryOrderStore();
        var tool = new OrderLookupTool(store, callingCustomerId: "CUST-A", enforceOwnership: true);

        var result = tool.GetOrderStatus(1002); // CUST-B's order

        Assert.DoesNotContain("Downing Street", result);
        Assert.Contains("Access denied", result);
    }

    [Fact]
    public void WithEnforceOwnershipTrue_StillAllowsTheCallersOwnOrder()
    {
        var store = new InMemoryOrderStore();
        var tool = new OrderLookupTool(store, callingCustomerId: "CUST-A", enforceOwnership: true);

        var result = tool.GetOrderStatus(1001); // CUST-A's own order

        Assert.Contains("Baker Street", result);
    }
}
