// Shared API V2. Only the client setup depends on Backpack.Net.
using Backpack.Net.Clients;
using CryptoExchange.Net.SharedApis;

using var rest = new BackpackRestClient();
using var socket = new BackpackSocketClient();

// Supply another exchange's matching capabilities to reuse the same functions.
// Let each client format the native name from the mode, base asset and quote asset.
var spot = new SharedSymbol(TradingMode.Spot, "SOL", "USDC");
var perpetual = new SharedSymbol(TradingMode.PerpetualLinear, "SOL", "USDC");
await PrintTickerAsync(rest.ExchangeApi.SharedApi, spot);
await PrintTickerAsync(rest.ExchangeApi.SharedApi, perpetual);
await WatchTickerAsync(socket.ExchangeApi.SharedApi, spot);

static async Task PrintTickerAsync(IGetTickerRest client, SharedSymbol symbol)
{
    var result = await client.GetTickerAsync(new GetTickerRequest(symbol));
    if (!result.Success)
    {
        Console.Error.WriteLine($"{symbol.TradingMode} ticker failed: {result.Error}");
        return;
    }

    var ticker = result.Data;
    Console.WriteLine($"{symbol.TradingMode} {ticker.Symbol} last {ticker.LastPrice?.ToString() ?? "unavailable"}");
}

static async Task WatchTickerAsync(ISubscribeTickerSocket client, SharedSymbol symbol)
{
    var result = await client.SubscribeToTickerUpdatesAsync(new SubscribeTickerRequest(symbol),
        update => Console.WriteLine($"{update.Data.Symbol} last {update.Data.LastPrice?.ToString() ?? "unavailable"}"));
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
}
