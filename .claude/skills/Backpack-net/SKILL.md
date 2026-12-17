---
name: backpack-net
description: Implement or review Backpack.Net integrations in C# and .NET applications using the BackpackExchange.Net NuGet package. Use for spot and perpetual trading, market data, account and transfer workflows, Ed25519 authentication, WebSocket subscriptions, Shared API V2 and dependency injection.
---

# Backpack.Net

Install with `dotnet add package BackpackExchange.Net`. The C# namespaces start with `Backpack.Net`.

- Reuse `BackpackRestClient` and `BackpackSocketClient` or register `services.AddBackpack()`. Both clients expose `ExchangeApi`. REST groups are `ExchangeData`, `Account` and `Trading`. Subscribe directly on the socket client's `ExchangeApi`.
- Discover symbols with `GetSymbolsAsync`. Spot and linear perpetual symbols use forms such as `SOL_USDC` and `SOL_USDC_PERP`. Use the exact listed name, decimal quantities and UTC timestamps.
- Public data needs no credentials. Private operations require .NET 8 or later and `BackpackCredentials(key, secret)` with a base64 Ed25519 public key and base64 32-byte private seed. Configure each transport you use.
- REST returns `HttpResult<T>` or `HttpResult`. Subscriptions return `WebSocketResult<UpdateSubscription>`. Await calls, forward `ct` and check `Success` before reading `Data`. Inspect `Error` on failure.
- Use `OrderSide` and `OrderType` for native orders. Check each batch item after outer success. Cancellation can succeed with null data.
- Keep handlers short. Retain the successful subscription and await `CloseAsync()` at shutdown. Reconcile missed account changes after reconnecting.
- Use `ExchangeApi.SharedApi` for portable code. Select the required capability and trading mode through `IBackpackSharedApiClient` when resolving clients dynamically.

## References

- Read [API surfaces](references/api-surfaces.md) for method selection, symbol catalogs, quantity units and tracking helpers.
- Read [usage examples](references/usage.md) for authentication, trading, WebSockets, pagination, Shared API V2 and dependency injection.
- Read [operational considerations](references/safety.md) before changing account state or retrying requests.

In a source checkout, see the [repository instructions](../../../AGENTS.md) and [complete examples](../../../Examples/ai-friendly/).
