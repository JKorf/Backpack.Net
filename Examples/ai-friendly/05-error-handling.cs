// Retry a public read and validate a proposed order locally. No orders are sent.
using Backpack.Net.Clients;
using Backpack.Net.Enums;
using Backpack.Net.Objects.Models;
using CryptoExchange.Net.Objects;

using var client = new BackpackRestClient();
using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(15));
var symbol = args.FirstOrDefault() ?? "SOL_USDC";
try
{
    var result = await ReadSymbolAsync(client, symbol, timeout.Token);
    if (!result.Success)
    {
        Console.Error.WriteLine($"{symbol} lookup failed: {result.Error?.ErrorType} {result.Error?.ErrorCode} {result.Error?.Message}");
        return;
    }

    var market = result.Data;
    if (market.SymbolType != SymbolType.Spot || market.OrderBookStatus != Backpack.Net.Enums.OrderBookStatus.Open)
    {
        Console.WriteLine($"This example expects an open spot market. Received {market.SymbolType}, {market.OrderBookStatus}.");
        return;
    }

    // Round down to the actual steps. Decimal places alone cannot enforce a step such as 0.05.
    var size = market.Filters.Quantity;
    var price = market.Filters.Price;
    if (size.StepQuantity <= 0 || price.TickQuantity <= 0)
    {
        Console.Error.WriteLine("Missing or invalid symbol increments.");
        return;
    }

    decimal quantity = RoundDown(1.234567m, size.StepQuantity);
    decimal limitPrice = RoundDown(123.456789m, price.TickQuantity);
    if (quantity <= 0 || quantity < size.MinQuantity || quantity > size.MaxQuantity ||
        limitPrice <= 0 || limitPrice < price.MinPrice || limitPrice > price.MaxPrice)
    {
        Console.WriteLine("Rounded quantity or price is outside the symbol limits.");
        return;
    }

    // The exchange can still reject the order based on current prices, funds or account limits.
    Console.WriteLine($"Preview only: {quantity} {market.BaseAsset} at {limitPrice} {market.QuoteAsset}");
}
catch (OperationCanceledException) when (timeout.IsCancellationRequested)
{
    Console.Error.WriteLine("Symbol lookup timed out.");
}

static decimal RoundDown(decimal value, decimal step) => Math.Floor(value / step) * step;

static async Task<HttpResult<BackpackSymbol>> ReadSymbolAsync(BackpackRestClient client, string symbol, CancellationToken ct)
{
    const int maxAttempts = 3;
    for (int attempt = 1; ; attempt++)
    {
        ct.ThrowIfCancellationRequested();
        var result = await client.ExchangeApi.ExchangeData.GetSymbolAsync(symbol, ct);
        if (result.Success || result.Error?.IsTransient != true || attempt == maxAttempts)
            return result;

        await Task.Delay(TimeSpan.FromMilliseconds(250 * attempt), ct);
    }
}

// Pass the result of Trading.PlaceMultipleOrdersAsync to this helper.
// A successful HTTP request can contain both accepted and rejected orders.
static class BatchOrderExample
{
    public static void Report(HttpResult<CallResult<BackpackOrder>[]> result)
    {
        if (!result.Success)
        {
            Console.Error.WriteLine($"Batch failed: {result.Error}");
            // A timeout can leave the outcome unknown. Reconcile orders before retrying.
            return;
        }

        for (int i = 0; i < result.Data.Length; i++)
        {
            var item = result.Data[i];
            if (item.Success)
                Console.WriteLine($"Item {i} returned order {item.Data.Id} ({item.Data.Status})");
            else
                Console.Error.WriteLine($"Item {i} failed: {item.Error}");
        }
    }
}
