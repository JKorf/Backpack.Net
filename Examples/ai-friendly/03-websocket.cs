// Watch two public books for 30 seconds. Add --private for account order updates.
using Backpack.Net;
using Backpack.Net.Clients;
using Backpack.Net.Enums;
using CryptoExchange.Net.Objects.Sockets;

var readAccount = args.Contains("--private");
using var client = new BackpackSocketClient(options =>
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

using var stop = new CancellationTokenSource();
Console.CancelKeyPress += (_, e) =>
{
    e.Cancel = true;
    stop.Cancel();
};

var subscriptions = new List<UpdateSubscription>();
try
{
    var books = await client.ExchangeApi.SubscribeToBookTickerUpdatesAsync(
        ["SOL_USDC", "SOL_USDC_PERP"], update =>
        {
            // Either side can be empty. Keep the callback short.
            var book = update.Data;
            var bid = book.BestBidPrice?.ToString() ?? "empty";
            var ask = book.BestAskPrice?.ToString() ?? "empty";
            Console.WriteLine($"{book.Timestamp:O} {book.Symbol} bid {bid}, ask {ask}");
        });
    if (!books.Success)
    {
        Console.Error.WriteLine(books.Error);
        return;
    }

    subscriptions.Add(books.Data);
    books.Data.ConnectionLost += () => Console.WriteLine("Book stream disconnected.");
    books.Data.ConnectionRestored += gap => Console.WriteLine($"Book stream restored after {gap}.");

    if (readAccount)
    {
        // Omitting the symbol subscribes to all orders on this account.
        var orders = await client.ExchangeApi.SubscribeToOrderUpdatesAsync(update =>
        {
            var order = update.Data;
            Console.WriteLine($"{order.Symbol} order {order.Id} {order.Status}, executed {order.ExecutedQuantity}");
            if (order.EventType == StreamEventType.OrderTrade)
                Console.WriteLine($"Trade {order.TradeId} for {order.TradeQuantity} at {order.TradePrice}");
        });
        if (!orders.Success)
        {
            Console.Error.WriteLine(orders.Error);
            return;
        }

        subscriptions.Add(orders.Data);
        orders.Data.ConnectionRestored += _ =>
            Console.WriteLine("Order stream restored. Reconcile missed changes with REST order and trade history.");
    }

    await Task.Delay(TimeSpan.FromSeconds(30), stop.Token);
}
catch (OperationCanceledException) when (stop.IsCancellationRequested)
{
    Console.WriteLine("Stopping subscriptions.");
}
finally
{
    await Task.WhenAll(subscriptions.Select(subscription => subscription.CloseAsync()));
}
