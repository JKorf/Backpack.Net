using Backpack.Net.Clients;
using CryptoExchange.Net.Objects;
using Microsoft.Extensions.Logging;
using Backpack.Net.Objects.Options;
using Microsoft.Extensions.Options;

// REST
var restClient = new BackpackRestClient();
var ticker = await restClient.ExchangeApi.ExchangeData.GetTickerAsync("ETH_USDC");
if (!ticker.Success)
{
    Console.WriteLine($"Failed to get ticker: {ticker.Error}");
    return;
}

Console.WriteLine($"Rest client ticker price for ETH_USDC: {ticker.Data.LastPrice}");

Console.WriteLine();
Console.WriteLine("Press enter to start websocket subscription");
Console.ReadLine();

// Websocket
// Optional, manually add logging
var logFactory = new LoggerFactory();
logFactory.AddProvider(new TraceLoggerProvider());

var socketClient = new BackpackSocketClient(Options.Create(new BackpackSocketOptions { }), logFactory);
var subscription = await socketClient.ExchangeApi.SubscribeToTickerUpdatesAsync("ETH_USDC", update =>
{
    Console.WriteLine($"Websocket client ticker price for ETH_USDC: {update.Data.LastPrice}");
});

if (!subscription.Success)
{
    Console.WriteLine($"Failed to subscribe to ticker updates: {subscription.Error}");
    return;
}

Console.ReadLine();
