// Linear perpetual market data and optional read-only position and funding history.
using Backpack.Net;
using Backpack.Net.Clients;
using Backpack.Net.Enums;
using CryptoExchange.Net.SharedApis;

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

var api = client.ExchangeApi;
var symbol = BackpackExchange.FormatSymbol("SOL", "USDC", TradingMode.PerpetualLinear);
var prices = await api.ExchangeData.GetMarkPricesAsync(SymbolType.Perpetual, symbol);
if (!prices.Success)
{
    Console.Error.WriteLine(prices.Error);
    return;
}

// A symbol filter still returns an array. A missing funding rate is different from zero.
var price = prices.Data.FirstOrDefault(p => p.Symbol == symbol);
if (price is null)
{
    Console.WriteLine($"No mark price available for {symbol}.");
    return;
}

Console.WriteLine($"{symbol} mark {price.MarkPrice}, index {price.IndexPrice?.ToString() ?? "unavailable"}");
Console.WriteLine($"Funding rate {price.FundingRate?.ToString("P6") ?? "unavailable"}, next funding {price.NextFundingTime?.ToString("O") ?? "unknown"}");

var interest = await api.ExchangeData.GetOpenInterestAsync([SymbolType.Perpetual], symbol);
if (!interest.Success)
{
    Console.Error.WriteLine(interest.Error);
    return;
}

var contracts = interest.Data.FirstOrDefault(x => x.Symbol == symbol)?.OpenInterest;
Console.WriteLine($"Open interest in contracts: {contracts?.ToString() ?? "unavailable"}");
if (!readAccount)
    return;

// Positions live under Trading. Funding payments belong to Account.
var positions = await api.Trading.GetOpenPositionsAsync(SymbolType.Perpetual, symbol);
if (!positions.Success)
{
    Console.Error.WriteLine(positions.Error);
    return;
}

if (!positions.Data.Any(p => p.NetQuantity != 0))
    Console.WriteLine($"No open position for {symbol}.");

foreach (var position in positions.Data.Where(p => p.NetQuantity != 0))
{
    var side = position.NetQuantity > 0 ? "long" : "short";
    Console.WriteLine($"{side} {Math.Abs(position.NetQuantity)} at {position.EntryPrice}, unrealized PnL {position.UnrealizedPnl}");
}

// Positive payments are credits and negative payments are debits.
var payments = await api.Account.GetFundingPaymentsAsync(symbol: symbol, limit: 5);
if (!payments.Success)
{
    Console.Error.WriteLine(payments.Error);
    return;
}

foreach (var payment in payments.Data)
    Console.WriteLine($"{payment.IntervalEndTimestamp:O} {payment.Symbol} {payment.Quantity:+0.########;-0.########;0}");
