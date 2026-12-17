// Spot market data and an optional account read. The order helper is never called.
using Backpack.Net;
using Backpack.Net.Clients;
using Backpack.Net.Enums;

var readAccount = args.Contains("--private");
using var client = new BackpackRestClient(options =>
{
    if (readAccount)
    {
        var key = Environment.GetEnvironmentVariable("BACKPACK_API_KEY");
        var seed = Environment.GetEnvironmentVariable("BACKPACK_API_SECRET");
        if (string.IsNullOrWhiteSpace(key) || string.IsNullOrWhiteSpace(seed))
            throw new InvalidOperationException("Set BACKPACK_API_KEY and BACKPACK_API_SECRET for --private.");

        options.ApiCredentials = new BackpackCredentials(key, seed);
    }
});

const string symbol = "SOL_USDC";
var api = client.ExchangeApi;
var market = await api.ExchangeData.GetSymbolAsync(symbol);
if (!market.Success)
{
    Console.Error.WriteLine($"Symbol lookup failed for {symbol}: {market.Error}");
    return;
}

var filters = market.Data.Filters;
Console.WriteLine($"{market.Data.BaseAsset}/{market.Data.QuoteAsset}  {market.Data.OrderBookStatus}");
Console.WriteLine($"Price tick {filters.Price.TickQuantity}, quantity step {filters.Quantity.StepQuantity}, minimum {filters.Quantity.MinQuantity}");

var ticker = await api.ExchangeData.GetTickerAsync(symbol);
if (!ticker.Success)
{
    Console.Error.WriteLine(ticker.Error);
    return;
}

Console.WriteLine($"Last trade {ticker.Data.LastPrice?.ToString() ?? "unavailable"}, volume {ticker.Data.Volume} {market.Data.BaseAsset}");
if (!readAccount)
    return;

var balances = await api.Account.GetBalancesAsync();
if (!balances.Success)
{
    Console.Error.WriteLine(balances.Error);
    return;
}

foreach (var balance in balances.Data.Where(b => b.Asset == market.Data.BaseAsset || b.Asset == market.Data.QuoteAsset))
    Console.WriteLine($"{balance.Asset} available {balance.Available}, locked {balance.Locked}, staked {balance.Staked}");

var orders = await api.Trading.GetOpenOrdersAsync(SymbolType.Spot, symbol);
if (!orders.Success)
{
    Console.Error.WriteLine(orders.Error);
    return;
}

foreach (var order in orders.Data)
    Console.WriteLine($"{order.Id} {order.Side} {order.Quantity} at {order.Price} ({order.Status})");

// Calling this helper places a real order. Validate the symbol, price and quantity first.
// Post-only orders can trade before cancellation. A cancellation can also fail.
static class LiveOrderExample
{
    public static async Task PlaceAndCancelAsync(BackpackRestClient client, string symbol, decimal quantity, decimal price, uint clientId)
    {
        var trading = client.ExchangeApi.Trading;
        var placed = await trading.PlaceOrderAsync(symbol, OrderSide.Buy, OrderType.Limit,
            quantity: quantity, price: price, clientId: clientId, postOnly: true, autoBorrow: false);
        if (!placed.Success)
        {
            Console.Error.WriteLine($"Submission for client ID {clientId}: {placed.Error}");
            // After a timeout, check open orders and history before deciding whether to resubmit.
            return;
        }

        string id = placed.Data.Id;
        Console.WriteLine($"Order {id} returned {placed.Data.Status}");
        if (placed.Data.Status is not (OrderStatus.New or OrderStatus.PartiallyFilled))
            return;

        var canceled = await trading.CancelOrderAsync(symbol, orderId: id);
        if (!canceled.Success)
            Console.Error.WriteLine($"Cancellation of {id} failed: {canceled.Error}");
        else if (canceled.Data is null)
            Console.WriteLine($"Cancellation accepted for {id}. Check open orders and history for the final state.");
        else
            Console.WriteLine($"Order {id} returned {canceled.Data.Status}, executed {canceled.Data.QuantityFilled}");
    }
}
