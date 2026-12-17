using CryptoExchange.Net.Testing;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using NUnit.Framework;
using System;
using System.Threading.Tasks;
using Backpack.Net.Clients;
using Backpack.Net.Objects.Models;
using Backpack.Net.Objects.Options;

namespace Backpack.Net.UnitTests
{
    [NonParallelizable]
    internal class BackpackSocketIntegrationTests : SocketIntegrationTest<BackpackSocketClient>
    {
        public override bool Run { get; set; } = false;

        public BackpackSocketIntegrationTests()
        {
        }

        public override BackpackSocketClient GetClient(ILoggerFactory loggerFactory)
        {
            var key = Environment.GetEnvironmentVariable("APIKEY");
            var sec = Environment.GetEnvironmentVariable("APISECRET");

            Authenticated = key != null && sec != null;
            return new BackpackSocketClient(Options.Create(new BackpackSocketOptions
            {
                OutputOriginalData = true,
                ApiCredentials = Authenticated ? new BackpackCredentials(key, sec) : null
            }), loggerFactory);
        }

        [TestCase]
        public async Task TestSubscriptions()
        {
            if (!Run)
                Assert.Ignore("Integration tests are disabled");

            await RunAndCheckUpdate<BackpackBookTicker>((client, handler) =>
                client.ExchangeApi.SubscribeToBookTickerUpdatesAsync("SOL_USDC", handler, default), true, false);
            await RunAndCheckUpdate<BackpackOrderBookUpdate>((client, handler) =>
                client.ExchangeApi.SubscribeToOrderBookUpdatesAsync("SOL_USDC", handler, default), true, false);
            await RunAndCheckUpdate<BackpackKlineUpdate>((client, handler) =>
                client.ExchangeApi.SubscribeToKlineUpdatesAsync("SOL_USDC", Enums.KlineInterval.OneHour, handler, default), true, false);
            await RunAndCheckUpdate<BackpackLiquidation>((client, handler) =>
                client.ExchangeApi.SubscribeToLiquidationUpdatesAsync("SOL_USDC_PERP", handler, default), true, false);
            await RunAndCheckUpdate<BackpackMarkPriceUpdate>((client, handler) =>
                client.ExchangeApi.SubscribeToMarkPriceUpdatesAsync("SOL_USDC_PERP", handler, default), true, false);
            await RunAndCheckUpdate<BackpackTickerUpdate>((client, handler) =>
                client.ExchangeApi.SubscribeToTickerUpdatesAsync("SOL_USDC", handler, default), true, false);
            await RunAndCheckUpdate<BackpackStockPrice>((client, handler) =>
                client.ExchangeApi.SubscribeToStockPriceUpdatesAsync("AAPL", handler, default), true, false);
            await RunAndCheckUpdate<BackpackStockIndicativeQuoteUpdate>((client, handler) =>
                client.ExchangeApi.SubscribeToStockIndicativeQuoteUpdatesAsync("AAPL", handler, default), true, false);
            await RunAndCheckUpdate<BackpackOpenInterestUpdate>((client, handler) =>
                client.ExchangeApi.SubscribeToOpenInterestUpdatesAsync("SOL_USDC_PERP", handler, default), true, false);
            await RunAndCheckUpdate<BackpackTradeUpdate>((client, handler) =>
                client.ExchangeApi.SubscribeToTradeUpdatesAsync("SOL_USDC_PERP", handler, default), true, false);
        } 
    }
}
