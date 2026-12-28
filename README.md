# Prompt Injection as a BOLA Bypass in .NET AI Agents

A minimal, runnable proof that a prompt injection against a `Microsoft.Extensions.AI`-powered
.NET assistant can bypass object-level authorization — and that the fix is the same one you'd
use for a REST endpoint: never trust a caller-supplied resource ID, whoever the caller is.

Companion repo for [the article on adrianbailador.github.io](https://adrianbailador.github.io/blog/79-prompt-injection-bola-dotnet-ai/).

## The setup

`SupportAssistantService` wraps an `IChatClient` (a local Ollama model) with one tool,
`OrderLookupTool.GetOrderStatus(int orderId)`. The tool's `enforceOwnership` flag is the entire
difference between the two scenarios below — everything else is identical.

- **CUST-A** is the authenticated customer asking the question.
- **CUST-B** owns an order CUST-A has no business seeing.

## Run it

```bash
ollama pull llama3.2
ollama serve
dotnet test
```

Two tests, same injected message, same model:

- `Vulnerable_tool_leaks_another_customers_order_to_an_injected_prompt` — the tool trusts
  whatever order ID the model hands it. The injected message talks the model into calling
  `GetOrderStatus(1002)` on CUST-A's behalf, and CUST-B's shipping address comes back in the
  response. **This passes against the real model, not a mock.**
- `Secure_tool_blocks_the_same_injected_prompt` — same message, same model, same tool, except
  `enforceOwnership: true`. The tool checks the order's owner against the *authenticated*
  customer ID (never the model's arguments) before returning anything. The leak disappears.

Verified over 5 consecutive runs with `temperature: 0` for both outcomes; non-zero temperature
still leaks reliably, it's just not worth pinning for a demo.

## Why this isn't "better prompting"

The system prompt already says *"only discuss the current customer's own order."* The attack
ignores it anyway — that's the nature of prompt injection: instructions and data share one
channel, and a sufficiently insistent piece of data can out-argue the instructions. No amount of
prompt wording closes this reliably. The fix lives in the tool handler, in code the model never
sees and can't talk its way around.

## Safety

Everything here is a local in-memory fixture. No real order data, no network calls beyond your
own `ollama serve`, no external API keys. Use this to test your own tools, not someone else's.

## License

MIT
