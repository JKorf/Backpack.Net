using Backpack.Net.Clients;
using Backpack.Net.Enums;
using CryptoExchange.Net.Objects;
using Backpack.Net.Objects.Models;
using Backpack.Net.Objects.Options;
using CryptoExchange.Net.Objects.Sockets;
using CryptoExchange.Net.SharedApis;
using CryptoExchange.Net.Testing;
using Microsoft.Extensions.Options;
using NUnit.Framework;
using NSec.Cryptography;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Backpack.Net.UnitTests
{
    [TestFixture]
    public class SocketSubscriptionTests
    {
        private const string Address = "wss://ws.backpack.exchange";

        private static async Task ValidateStreamAsync<T>(
            Func<BackpackSocketClient, Action<DataEvent<T>>, Task<WebSocketResult<UpdateSubscription>>> subscribe, string name)
        {
            using var client = new BackpackSocketClient();
            var tester = new SocketSubscriptionValidator<BackpackSocketClient>(client, "Subscriptions/Exchange", Address, "data");
            await tester.ValidateAsync(subscribe, name);
        }

        internal static BackpackSocketClient CreatePrivateClient()
            => new BackpackSocketClient(opts => opts.ApiCredentials = new BackpackCredentials(RestRequestTests.TestKey, RestRequestTests.TestSeed));

        private static async Task ValidatePrivateStreamAsync<T>(
            Func<BackpackSocketClient, Action<DataEvent<T>>, Task<WebSocketResult<UpdateSubscription>>> subscribe, string name)
        {
            using var client = CreatePrivateClient();
            var tester = new SocketSubscriptionValidator<BackpackSocketClient>(client, "Subscriptions/Exchange", Address, "data");
            await tester.ValidateAsync(subscribe, name);
        }

        [Test]
        public Task ValidateBalanceUpdateSubscription()
            => ValidatePrivateStreamAsync<BackpackBalanceUpdate>((client, handler) =>
                client.ExchangeApi.SubscribeToBalanceUpdatesAsync(handler), "BalanceUpdate");

        [Test]
        public Task ValidateFundingPaymentUpdateSubscription()
            => ValidatePrivateStreamAsync<BackpackFundingPaymentUpdate>((client, handler) =>
                client.ExchangeApi.SubscribeToFundingPaymentUpdatesAsync("SOL_USDC_PERP", handler), "FundingPaymentUpdate");

        [Test]
        public Task ValidateOrderUpdateSubscription()
            => ValidatePrivateStreamAsync<BackpackOrderUpdate>((client, handler) =>
                client.ExchangeApi.SubscribeToOrderUpdatesAsync(handler), "OrderUpdate");

        [Test]
        public Task ValidatePositionUpdateSubscription()
            => ValidatePrivateStreamAsync<BackpackPositionUpdate>((client, handler) =>
                client.ExchangeApi.SubscribeToPositionUpdatesAsync("SOL_USDC_PERP", handler), "PositionUpdate");

        [Test]
        public Task ValidateRfqUpdateSubscription()
            => ValidatePrivateStreamAsync<BackpackRfqUpdate>((client, handler) =>
                client.ExchangeApi.SubscribeToRfqUpdatesAsync(handler), "RfqUpdate");

        [Test]
        public Task ValidateActiveRfqSubscription()
            => ValidatePrivateStreamAsync<BackpackRfqUpdate>((client, handler) =>
                client.ExchangeApi.SubscribeToActiveRfqUpdatesAsync("SOL_USDC_PERP", handler), "ActiveRfq");

        [Test]
        public async Task ActiveRfqRequiresQuotingPermission()
        {
            using var client = CreatePrivateClient();
            var socket = TestHelpers.ConfigureSocketClient(client, Address);
            socket.OnMessageSend += frame =>
            {
                var id = JsonSerializer.Deserialize<JsonElement>(frame).GetProperty("id").GetString();
                socket.InvokeMessage(JsonSerializer.Serialize(new { id, error = new { code = 4013, message = "Permission denied" } }));
            };

            var result = await client.ExchangeApi.SubscribeToActiveRfqUpdatesAsync(_ => { });
            Assert.That(result.Error?.ErrorCode, Is.EqualTo("4013"));
        }

        [Test]
        public async Task PrivateStreamRequiresCredentials()
        {
            using var client = new BackpackSocketClient();
            TestHelpers.ConfigureSocketClient(client, Address);
            var result = await client.ExchangeApi.SubscribeToBalanceUpdatesAsync(_ => { });
            Assert.That(result.Error, Is.TypeOf<NoApiCredentialsError>());
        }

        [Test]
        public async Task PrivateStreamSignaturesAndPositionSnapshot()
        {
            using var client = CreatePrivateClient();
            var socket = TestHelpers.ConfigureSocketClient(client, Address);
            var requests = new List<JsonElement>();
            socket.OnMessageSend += frame =>
            {
                var request = JsonSerializer.Deserialize<JsonElement>(frame);
                requests.Add(request);
                socket.InvokeMessage(JsonSerializer.Serialize(new { id = request.GetProperty("id").GetString(), error = (object)null }));
            };

            var updates = new List<DataEvent<BackpackPositionUpdate>>();
            var positions = await client.ExchangeApi.SubscribeToPositionUpdatesAsync(updates.Add);
            Assert.That(positions.Success, Is.True, positions.Error?.ToString());
            var orders = await client.ExchangeApi.SubscribeToOrderUpdatesAsync(["SOL_USDC", "BTC_USDC_PERP"], _ => { });
            Assert.That(orders.Success, Is.True, orders.Error?.ToString());
            Assert.That(requests[0].GetProperty("params")[0].GetString(), Is.EqualTo("account.positionUpdate"));
            Assert.That(requests[1].GetProperty("params").Deserialize<string[]>(), Is.EqualTo(new[] { "account.orderUpdate.SOL_USDC", "account.orderUpdate.BTC_USDC_PERP" }));
            var algorithm = SignatureAlgorithm.Ed25519;
            var key = PublicKey.Import(algorithm, Convert.FromBase64String(RestRequestTests.TestKey), KeyBlobFormat.RawPublicKey);
            foreach (var request in requests)
            {
                var signature = request.GetProperty("signature").Deserialize<string[]>();
                Assert.That(signature, Has.Length.EqualTo(4));
                Assert.That(signature[0], Is.EqualTo(RestRequestTests.TestKey));
                Assert.That(signature[3], Is.EqualTo("5000"));
                var payload = Encoding.UTF8.GetBytes($"instruction=subscribe&timestamp={signature[2]}&window={signature[3]}");
                Assert.That(algorithm.Verify(key, payload, Convert.FromBase64String(signature[1])), Is.True);
            }

            socket.InvokeMessage("""{"stream":"account.positionUpdate","data":{"E":1730225470648996,"T":1730225470647080,"s":"SOL_USDC_PERP","i":18446744073709551615,"p":"0","q":"-1.25"}}""");
            socket.InvokeMessage("""{"stream":"account.positionUpdate","data":{"e":"positionClosed","E":1730225471648996,"T":1730225471647080,"s":"SOL_USDC_PERP","i":18446744073709551615,"p":"1.45"}}""");
            Assert.That(updates, Has.Count.EqualTo(2));
            Assert.That(updates[0].UpdateType, Is.EqualTo(SocketUpdateType.Snapshot));
            Assert.That(updates[0].Data.PositionId, Is.EqualTo(ulong.MaxValue));
            Assert.That(updates[0].Data.NetQuantity, Is.EqualTo(-1.25m));
            Assert.That(updates[1].UpdateType, Is.EqualTo(SocketUpdateType.Update));
            Assert.That(updates[1].Data.EventType, Is.EqualTo(StreamEventType.PositionClosed));
            Assert.That(updates[1].Data.NetQuantity, Is.Null);
            await positions.Data.CloseAsync();
            Assert.That(requests.Last().GetProperty("method").GetString(), Is.EqualTo("UNSUBSCRIBE"));
            Assert.That(requests.Last().GetProperty("signature").Deserialize<string[]>(), Is.EqualTo(new[] { RestRequestTests.TestKey }));
        }

        [Test]
        public Task ValidateBookTickerSubscription()
            => ValidateStreamAsync<BackpackBookTicker>((client, handler) =>
                client.ExchangeApi.SubscribeToBookTickerUpdatesAsync("SOL_USDC", handler), "BookTicker");

        [Test]
        public Task ValidateOrderBookSubscription()
            => ValidateStreamAsync<BackpackOrderBookUpdate>((client, handler) =>
                client.ExchangeApi.SubscribeToOrderBookUpdatesAsync("SOL_USDC", handler), "OrderBook");

        [Test]
        public Task ValidateKlineSubscription()
            => ValidateStreamAsync<BackpackKlineUpdate>((client, handler) =>
                client.ExchangeApi.SubscribeToKlineUpdatesAsync("SOL_USDC", KlineInterval.OneMinute, handler), "Kline");

        [Test]
        public Task ValidateExternalKlineSubscription()
            => ValidateStreamAsync<BackpackKlineUpdate>((client, handler) =>
                client.ExchangeApi.SubscribeToExternalKlineUpdatesAsync("AAPL.US_USDC", KlineInterval.OneMinute, handler), "ExternalKline");

        [Test]
        public Task ValidateLiquidationSubscription()
            => ValidateStreamAsync<BackpackLiquidation>((client, handler) =>
                client.ExchangeApi.SubscribeToLiquidationUpdatesAsync("SOL_USDC_PERP", handler), "Liquidation");

        [Test]
        public Task ValidateMarkPriceSubscription()
            => ValidateStreamAsync<BackpackMarkPriceUpdate>((client, handler) =>
                client.ExchangeApi.SubscribeToMarkPriceUpdatesAsync("SOL_USDC_PERP", handler), "MarkPrice");

        [Test]
        public Task ValidateTickerSubscription()
            => ValidateStreamAsync<BackpackTickerUpdate>((client, handler) =>
                client.ExchangeApi.SubscribeToTickerUpdatesAsync("SOL_USDC", handler), "Ticker");

        [Test]
        public Task ValidateExternalTickerSubscription()
            => ValidateStreamAsync<BackpackTickerUpdate>((client, handler) =>
                client.ExchangeApi.SubscribeToExternalTickerUpdatesAsync("AAPL.US_USDC", handler), "ExternalTicker");

        [Test]
        public Task ValidateStockPriceSubscription()
            => ValidateStreamAsync<BackpackStockPrice>((client, handler) =>
                client.ExchangeApi.SubscribeToStockPriceUpdatesAsync("BRK.B", handler), "StockPrice");

        [Test]
        public Task ValidateStockIndicativeQuoteSubscription()
            => ValidateStreamAsync<BackpackStockIndicativeQuoteUpdate>((client, handler) =>
                client.ExchangeApi.SubscribeToStockIndicativeQuoteUpdatesAsync("0700.HK", handler), "StockIndicativeQuote");

        [Test]
        public Task ValidateOpenInterestSubscription()
            => ValidateStreamAsync<BackpackOpenInterestUpdate>((client, handler) =>
                client.ExchangeApi.SubscribeToOpenInterestUpdatesAsync("SOL_USDC_PERP", handler), "OpenInterest");

        [Test]
        public Task ValidateTradeSubscription()
            => ValidateStreamAsync<BackpackTradeUpdate>((client, handler) =>
                client.ExchangeApi.SubscribeToTradeUpdatesAsync("SOL_USDC", handler), "Trade");

        [Test]
        public async Task ExternalOneSecondCandlesAreRejected()
        {
            using var client = new BackpackSocketClient();
            var result = await client.ExchangeApi.SubscribeToExternalKlineUpdatesAsync("AAPL.US_USDC", KlineInterval.OneSecond, _ => { });
            Assert.That(result.Error, Is.TypeOf<ArgumentError>());
        }

        [TestCase(DepthInterval.TwoHundredMilliseconds, "200ms")]
        [TestCase(DepthInterval.SixHundredMilliseconds, "600ms")]
        [TestCase(DepthInterval.OneSecond, "1000ms")]
        public async Task AggregatedDepthPreservesUpdateRange(DepthInterval interval, string window)
        {
            using var client = new BackpackSocketClient();
            var socket = TestHelpers.ConfigureSocketClient(client, Address);
            var stream = $"depth.{window}.SOL_USDC";
            socket.OnMessageSend += frame =>
            {
                var request = JsonSerializer.Deserialize<JsonElement>(frame);
                Assert.That(request.GetProperty("params")[0].GetString(), Is.EqualTo(stream));
                socket.InvokeMessage(JsonSerializer.Serialize(new { id = request.GetProperty("id").GetString(), error = (object)null }));
            };
            var updates = new List<DataEvent<BackpackOrderBookUpdate>>();
            var result = await client.ExchangeApi.SubscribeToOrderBookUpdatesAsync("SOL_USDC", updates.Add, interval);
            Assert.That(result.Success, Is.True, result.Error?.ToString());
            socket.InvokeMessage("""{"stream":"depth.SOL_USDC","data":{"e":"depth","E":1730225470648996,"s":"SOL_USDC","T":1730225470647080,"U":5000000000,"u":5000000005,"a":[["142.5","2.15"]],"b":[["141","0"]]}}""".Replace("depth.SOL_USDC", stream));
            var update = updates.Single();
            Assert.That(update.Data.FirstUpdateId, Is.EqualTo(5000000000L));
            Assert.That(update.SequenceNumber, Is.EqualTo(5000000005L));
            Assert.That(update.Data.Bids.Single().Quantity, Is.Zero);
            Assert.That(update.Data.Asks.Single().Price, Is.EqualTo(142.5m));
        }

        [Test]
        public async Task ValidateConcurrentSubscriptions()
        {
            using var client = new BackpackSocketClient();
            var tester = new SocketSubscriptionValidator<BackpackSocketClient>(client, "Subscriptions/Exchange", Address, "data");
            await tester.ValidateConcurrentAsync<BackpackBookTicker>(
                (c, handler) => c.ExchangeApi.SubscribeToBookTickerUpdatesAsync("SOL_USDC", handler),
                (c, handler) => c.ExchangeApi.SubscribeToBookTickerUpdatesAsync("BTC_USDC_PERP", handler),
                "ConcurrentBookTickers");
        }

        [Test]
        public async Task ValidateMultipleBookTickers()
        {
            using var client = new BackpackSocketClient(opts => opts.OutputOriginalData = true);
            var socket = TestHelpers.ConfigureSocketClient(client, Address);
            var requests = new List<JsonElement>();
            socket.OnMessageSend += frame =>
            {
                var request = JsonSerializer.Deserialize<JsonElement>(frame);
                requests.Add(request);
                socket.InvokeMessage(JsonSerializer.Serialize(new { id = request.GetProperty("id").GetString(), error = (object)null }));
            };

            var updates = new List<DataEvent<BackpackBookTicker>>();
            var result = await client.ExchangeApi.SubscribeToBookTickerUpdatesAsync(["SOL_USDC", "BTC_USDC_PERP"], updates.Add);
            Assert.That(result.Success, Is.True, result.Error?.ToString());
            const string message = """{"stream":"bookTicker.BTC_USDC_PERP","data":{"e":"bookTicker","E":1730225470648996,"T":1730225470647080,"s":"BTC_USDC_PERP","u":5000000021,"b":"141.25","B":"1.25","a":null,"A":null}}""";
            socket.InvokeMessage(message);
            socket.InvokeMessage("""{"stream":"bookTicker.SOL_USDC","data":{"e":"bookTicker","E":1730225470648996,"T":1730225470647080,"s":"SOL_USDC","u":5000000021,"b":"141.25","B":"1.25","a":"141.50","A":"0.1"}}""");
            Assert.That(updates.Count, Is.EqualTo(2));
            var first = updates[0];
            Assert.That(first.StreamId, Is.EqualTo("bookTicker.BTC_USDC_PERP"));
            Assert.That(first.Symbol, Is.EqualTo("BTC_USDC_PERP"));
            Assert.That(first.SequenceNumber, Is.EqualTo(5000000021L));
            Assert.That(first.OriginalData, Is.EqualTo(message));
            Assert.That(first.DataTime, Is.EqualTo(DateTime.UnixEpoch.AddTicks(17302254706489960)));
            Assert.That(first.Data.Timestamp, Is.EqualTo(DateTime.UnixEpoch.AddTicks(17302254706470800)));
            Assert.That(first.Data.BestBidPrice, Is.EqualTo(141.25m));
            Assert.That(first.Data.BestBidQuantity, Is.EqualTo(1.25m));
            Assert.That(first.Data.BestAskPrice, Is.Null);
            Assert.That(first.Data.BestAskQuantity, Is.Null);
            Assert.That(updates[1].Data.BestAskPrice, Is.EqualTo(141.5m));
            Assert.That(updates[1].Data.BestAskQuantity, Is.EqualTo(0.1m));

            // Keep the connection open so closing the first subscription sends UNSUBSCRIBE.
            var shared = new List<DataEvent<SharedBookTicker>>();
            using var rest = new BackpackRestClient();
            var sharedClient = new BackpackSharedApiClient(rest, client, Options.Create(BackpackOptions.Create()));
            var other = await sharedClient.Socket.SubscribeToBookTickerUpdatesAsync(
                new SubscribeBookTickerRequest(new SharedSymbol(TradingMode.Spot, "ETH", "USDC")), shared.Add);
            Assert.That(other.Success, Is.True, other.Error?.ToString());
            Assert.That(requests[1].GetProperty("params")[0].GetString(), Is.EqualTo("bookTicker.ETH_USDC"));
            Assert.That(requests[1].TryGetProperty("signature", out _), Is.False);
            await result.Data.CloseAsync();
            Assert.That(requests.Select(r => r.GetProperty("method").GetString()), Is.EqualTo(new[] { "SUBSCRIBE", "SUBSCRIBE", "UNSUBSCRIBE" }));
            Assert.That(requests.Select(r => r.GetProperty("id").GetString()), Is.Unique);
            foreach (var request in new[] { requests[0], requests[2] })
                Assert.That(request.GetProperty("params").Deserialize<string[]>(), Is.EqualTo(new[] { "bookTicker.SOL_USDC", "bookTicker.BTC_USDC_PERP" }));
            socket.InvokeMessage(message.Replace("BTC_USDC_PERP", "ETH_USDC"));
            Assert.That(shared.Single().Data.BestBidPrice, Is.EqualTo(141.25m));
            Assert.That(shared.Single().Data.BestAskQuantities.QuantityInBaseAsset, Is.Null);
            await other.Data.CloseAsync();
        }

        [Test]
        public async Task InvalidSymbolReturnsServerError()
        {
            using var client = new BackpackSocketClient();
            var socket = TestHelpers.ConfigureSocketClient(client, Address);
            socket.OnMessageSend += frame =>
            {
                var id = JsonSerializer.Deserialize<JsonElement>(frame).GetProperty("id").GetString();
                socket.InvokeMessage(JsonSerializer.Serialize(new { id, error = new { code = 4014, message = "Invalid symbol" } }));
            };

            var result = await client.ExchangeApi.SubscribeToBookTickerUpdatesAsync("UNKNOWN", _ => { });
            Assert.That(result.Success, Is.False);
            Assert.That(result.Error!.ErrorCode, Is.EqualTo("4014"));
        }

        [TestCase(0)]
        [TestCase(1001)]
        public async Task InvalidStreamCountFailsLocally(int count)
        {
            using var client = new BackpackSocketClient();
            var result = await client.ExchangeApi.SubscribeToBookTickerUpdatesAsync(Enumerable.Repeat("SOL_USDC", count), _ => { });
            Assert.That(result.Success, Is.False);
        }
    }
}
