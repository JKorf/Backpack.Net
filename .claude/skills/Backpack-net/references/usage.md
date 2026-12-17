# Usage examples

Use the imports below with each snippet. The snippets are independent. Where `client` is already in scope, use a reusable `BackpackRestClient` with credentials for private calls. See [API surfaces](api-surfaces.md) for routing and [operational considerations](safety.md) before submitting orders.

## Imports

```csharp
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Backpack.Net;
using Backpack.Net.Clients;
using Backpack.Net.Enums;
using Backpack.Net.Interfaces.Clients;
using Backpack.Net.Objects.Models;
using CryptoExchange.Net.SharedApis;
using Microsoft.Extensions.DependencyInjection;
```

## Public ticker and results

```csharp
using var client = new BackpackRestClient();
var ticker = await client.ExchangeApi.ExchangeData.GetTickerAsync("SOL_USDC");
if (!ticker.Success)
{
    Console.Error.WriteLine($"{ticker.Error?.ErrorCode} {ticker.Error?.Message}");
    return;
}
Console.WriteLine(ticker.Data.LastPrice?.ToString() ?? "No last trade");
```

## Authentication

Set the example environment variables to the base64 Ed25519 public key and base64 32-byte private seed. Authenticated calls require .NET 8 or later. The .NET Standard builds throw `PlatformNotSupportedException`. The client handles signing.

```csharp
var key = Environment.GetEnvironmentVariable("BACKPACK_API_KEY");
var seed = Environment.GetEnvironmentVariable("BACKPACK_API_SECRET");
if (string.IsNullOrWhiteSpace(key) || string.IsNullOrWhiteSpace(seed))
    throw new InvalidOperationException("Set Backpack credentials first.");

var credentials = new BackpackCredentials(key, seed);
using var client = new BackpackRestClient(options =>
{
    options.ApiCredentials = credentials;
    options.ReceiveWindow = TimeSpan.FromSeconds(5);
});
```

## Account balances

```csharp
var balances = await client.ExchangeApi.Account.GetBalancesAsync();
if (!balances.Success)
{
    Console.Error.WriteLine(balances.Error);
    return;
}
foreach (var balance in balances.Data)
    Console.WriteLine($"{balance.Asset} available {balance.Available}, locked {balance.Locked}, staked {balance.Staked}");
```

## Limit order and cancellation

Calling this function submits a live order and attempts to cancel it if still open. Supply a validated base quantity, price and unique client ID. An order can trade before cancellation.

```csharp
static async Task PlaceAndCancelAsync(IBackpackRestClient client, decimal quantity,
    decimal price, uint clientId, CancellationToken ct)
{
    const string symbol = "SOL_USDC";
    var trading = client.ExchangeApi.Trading;
    var order = await trading.PlaceOrderAsync(symbol, OrderSide.Buy, OrderType.Limit,
        quantity: quantity, price: price, clientId: clientId, postOnly: true, autoBorrow: false, ct: ct);
    if (!order.Success)
    {
        Console.Error.WriteLine(order.Error);
        return;
    }
    if (order.Data.Status is not (OrderStatus.New or OrderStatus.PartiallyFilled))
        return;

    var cancel = await trading.CancelOrderAsync(symbol, orderId: order.Data.Id, ct: ct);
    if (!cancel.Success)
        Console.Error.WriteLine(cancel.Error);
    else
        Console.WriteLine(cancel.Data?.Status.ToString() ?? "Accepted. Verify final order status.");
}
```

## Batch results

Given an `IEnumerable<BackpackOrderRequest>` named `orders`, this submits live orders. Check both levels of the result.

```csharp
var batch = await client.ExchangeApi.Trading.PlaceMultipleOrdersAsync(orders);
if (!batch.Success)
{
    Console.Error.WriteLine(batch.Error);
    return;
}
foreach (var item in batch.Data)
{
    if (item.Success)
        Console.WriteLine($"{item.Data.Id} {item.Data.Status}");
    else
        Console.Error.WriteLine(item.Error);
}
```

## Perpetual positions

```csharp
var positions = await client.ExchangeApi.Trading.GetOpenPositionsAsync(SymbolType.Perpetual, "SOL_USDC_PERP");
if (!positions.Success)
{
    Console.Error.WriteLine(positions.Error);
    return;
}
foreach (var p in positions.Data.Where(p => p.NetQuantity != 0))
    Console.WriteLine($"{p.Symbol} net {p.NetQuantity}, entry {p.EntryPrice}, unrealized PnL {p.UnrealizedPnl}");
```

## WebSocket lifecycle

```csharp
using var socketClient = new BackpackSocketClient();
var result = await socketClient.ExchangeApi.SubscribeToBookTickerUpdatesAsync(
    new[] { "SOL_USDC", "SOL_USDC_PERP" }, update =>
    {
        var book = update.Data;
        if (book.BestBidPrice is decimal bid && book.BestAskPrice is decimal ask)
            Console.WriteLine($"{book.Symbol} spread {ask - bid}");
    });
if (!result.Success)
{
    Console.Error.WriteLine(result.Error);
    return;
}
result.Data.ConnectionLost += () => Console.WriteLine("Disconnected");
result.Data.ConnectionRestored += gap => Console.WriteLine($"Restored after {gap}");
try
{
    await Task.Delay(TimeSpan.FromSeconds(15));
}
finally
{
    await result.Data.CloseAsync();
}
```

## Private order updates

Use `credentials` from [authentication](#authentication). Omitting the symbol subscribes to all orders on the account. Use the same result check and cleanup as in [WebSocket lifecycle](#websocket-lifecycle).

```csharp
using var socketClient = new BackpackSocketClient(o => o.ApiCredentials = credentials);
var result = await socketClient.ExchangeApi.SubscribeToOrderUpdatesAsync(update =>
{
    var order = update.Data;
    Console.WriteLine($"{order.Symbol} {order.Id} {order.Status}");
    if (order.EventType == StreamEventType.OrderTrade)
        Console.WriteLine($"Trade {order.TradeId} at {order.TradePrice} for {order.TradeQuantity}");
});
if (!result.Success)
{
    Console.Error.WriteLine(result.Error);
    return;
}
try
{
    await Task.Delay(TimeSpan.FromSeconds(15));
}
finally
{
    await result.Data.CloseAsync();
}
```

## Shared API V2

```csharp
IGetTickerRest ticker = client.ExchangeApi.SharedApi;
var symbol = new SharedSymbol(TradingMode.Spot, "SOL", "USDC");
var result = await ticker.GetTickerAsync(new GetTickerRequest(symbol));
if (result.Success)
    Console.WriteLine(result.Data.LastPrice?.ToString() ?? "No last trade");
else
    Console.Error.WriteLine(result.Error);
```

## Pagination

For native history methods use the declared filters, limit and offset. For Shared API V2, reuse the request and follow `NextPageRequest`. A filtered page can be empty and still have a continuation.

```csharp
IGetKlinesRest candles = client.ExchangeApi.SharedApi;
var symbol = new SharedSymbol(TradingMode.Spot, "SOL", "USDC");
var end = DateTime.UtcNow;
var request = new GetKlinesRequest(symbol, SharedKlineInterval.OneHour,
    startTime: end.AddDays(-7), endTime: end, limit: 48);
PageRequest? page = null;
do
{
    var result = await candles.GetKlinesAsync(request, page);
    if (!result.Success)
    {
        Console.Error.WriteLine(result.Error);
        break;
    }
    foreach (var candle in result.Data)
        Console.WriteLine($"{candle.OpenTime:O} {candle.ClosePrice}");
    page = result.NextPageRequest;
} while (page is not null);
```

## Dependency injection

In an existing host, register `services.AddBackpack()` and inject the required interfaces. The options delegate and configuration section overloads support top-level credentials and environment settings with overrides under `Rest` and `Socket`.

```csharp
using var provider = new ServiceCollection().AddLogging().AddBackpack().BuildServiceProvider();
var shared = provider.GetRequiredService<IBackpackSharedApiClient>();
var resolution = shared.GetCapability<IGetTickerRest>(TradingMode.PerpetualLinear);
if (resolution is null)
    return;

var symbol = new SharedSymbol(TradingMode.PerpetualLinear, "SOL", "USDC");
var result = await resolution.Capability.GetTickerAsync(new GetTickerRequest(symbol));
if (result.Success)
    Console.WriteLine(result.Data.LastPrice?.ToString() ?? "No last trade");
else
    Console.Error.WriteLine(result.Error);
```

## Complete examples (checkout-only)

The documentation test compiles these programs without running them. They use live public data by default. Pass `--private` to the first three for optional account reads.

- [Unified quickstart](../../../../Examples/ai-friendly/01-unified-quickstart.cs)
- [Derivatives](../../../../Examples/ai-friendly/02-derivatives.cs)
- [WebSockets](../../../../Examples/ai-friendly/03-websocket.cs)
- [Shared API V2](../../../../Examples/ai-friendly/04-multi-exchange.cs)
- [Error handling](../../../../Examples/ai-friendly/05-error-handling.cs)
