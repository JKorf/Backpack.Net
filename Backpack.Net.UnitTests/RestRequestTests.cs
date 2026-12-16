using Backpack.Net.Clients;
using Backpack.Net.Enums;
using CryptoExchange.Net.Objects;
using CryptoExchange.Net.Testing;
using NUnit.Framework;
using System;
using System.Threading.Tasks;

namespace Backpack.Net.UnitTests
{
    [TestFixture]
    public class RestRequestTests
    {
        [Test]
        public async Task ValidateExchangeDataCalls()
        {
            var client = new BackpackRestClient(opts =>
            {
                opts.AutoTimestamp = false;
                opts.ApiCredentials = new BackpackCredentials("123", "456");
            });
            var tester = new RestRequestValidator<BackpackRestClient>(client, "Endpoints/Exchange/ExchangeData", "https://api.backpack.exchange", IsAuthenticated);
            await tester.ValidateAsync(client => client.ExchangeApi.ExchangeData.GetSymbolsAsync(SymbolType.Spot), "GetSymbols");
            await tester.ValidateAsync(client => client.ExchangeApi.ExchangeData.GetSymbolAsync("SOL_USDC"), "GetSymbol");
            await tester.ValidateAsync(async client =>
            {
                var result = await client.ExchangeApi.ExchangeData.GetOrderBookAsync("SOL_USDC", 5);
                Assert.That(result.Success, Is.True, result.Error?.ToString());
                Assert.That(result.Data.Timestamp, Is.EqualTo(DateTime.UnixEpoch.AddTicks(17356896001234560)));
                Assert.That(result.Data.Asks[0].Quantity, Is.EqualTo(194.11m));
                Assert.That(result.Data.Bids[0].Price, Is.EqualTo(55.21m));
                return result;
            }, "GetOrderBook");

            var start = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc);
            await tester.ValidateAsync(client => client.ExchangeApi.ExchangeData.GetKlinesAsync(
                "AAPL.US_USDC", KlineInterval.OneHour, start, KlinePriceType.Last, MarketDataSource.External, false, start.AddHours(1)), "GetKlines");
            await tester.ValidateAsync(client => client.ExchangeApi.ExchangeData.GetTickerAsync(
                "SOL_USDC", TickerInterval.OneWeek, MarketDataSource.Venue), "GetTicker");
            await tester.ValidateAsync(async client =>
            {
                var result = await client.ExchangeApi.ExchangeData.GetTickersAsync([SymbolType.Spot, SymbolType.Perpetual], TickerInterval.OneDay, MarketDataSource.Venue);
                Assert.That(new Uri(result.RequestUrl!).Query.TrimStart('?').Split('&'),
                    Is.EquivalentTo(new[] { "marketType=SPOT", "marketType=PERP", "interval=1d", "source=Venue" }));
                return result;
            }, "GetTickers");
        }

        private bool IsAuthenticated(IHttpResult result)
        {
            return false;
        }
    }
}
