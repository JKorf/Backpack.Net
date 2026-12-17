using Backpack.Net.Interfaces;
using CryptoExchange.Net;
using CryptoExchange.Net.OrderBook.V2.Interfaces;
using CryptoExchange.Net.SharedApis;
using Microsoft.Extensions.DependencyInjection;
using Spectre.Console;

var collection = new ServiceCollection();
collection.AddBackpack();
var provider = collection.BuildServiceProvider();

var bookFactory = provider.GetRequiredService<IClientOrderBookFactory>();

// Create and start the order book
var book = bookFactory.Create(new SharedSymbol(TradingMode.Spot, "ETH", "USDC"));
var result = await book.StartAsync();
if (!result.Success)
{
    Console.WriteLine(result);
    return;
}

// Create Spectre table
var table = new Table();
table.ShowRowSeparators = true;
table.AddColumn("Bid Quantity", x => { x.RightAligned(); })
     .AddColumn("Bid Price", x => { x.RightAligned(); })
     .AddColumn("Ask Price", x => { x.LeftAligned(); })
     .AddColumn("Ask Quantity", x => { x.LeftAligned(); });

for(var i = 0; i < 10; i++)
    table.AddEmptyRow();

await AnsiConsole.Live(table)
    .StartAsync(async ctx =>
    {
        while (true)
        {
            var snapshot = book.Book;
            for (var i = 0; i < 10; i++)
            {
                var bid = snapshot.Bids.ElementAt(i);
                var ask = snapshot.Asks.ElementAt(i);
                table.UpdateCell(i, 0, ExchangeHelpers.Normalize(bid.Value).ToString());
                table.UpdateCell(i, 1, ExchangeHelpers.Normalize(bid.Key).ToString());
                table.UpdateCell(i, 2, ExchangeHelpers.Normalize(ask.Key).ToString());
                table.UpdateCell(i, 3, ExchangeHelpers.Normalize(ask.Value).ToString());
            }

            ctx.Refresh();
            await Task.Delay(500);
        }
    });
