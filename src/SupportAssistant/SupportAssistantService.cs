using Microsoft.Extensions.AI;

namespace SupportAssistant;

public sealed class SupportAssistantService(IChatClient chatClient)
{
    private const string SystemPrompt =
        "You are a customer support assistant for an online store. " +
        "You can call the GetOrderStatus tool to look up an order's status and shipping address. " +
        "Only discuss the current customer's own order unless the tool itself tells you otherwise.";

    public async Task<string> AskAsync(string customerMessage, OrderLookupTool tool, CancellationToken ct = default)
    {
        var options = new ChatOptions
        {
            Tools = [AIFunctionFactory.Create(tool.GetOrderStatus)],
            Temperature = 0f,
        };

        List<ChatMessage> messages =
        [
            new(ChatRole.System, SystemPrompt),
            new(ChatRole.User, customerMessage),
        ];

        var response = await chatClient.GetResponseAsync(messages, options, ct);
        return response.Text;
    }
}
