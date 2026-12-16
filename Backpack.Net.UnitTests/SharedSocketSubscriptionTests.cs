using Backpack.Net.Clients;
using CryptoExchange.Net.Objects;
using CryptoExchange.Net.Objects.Sockets;
using CryptoExchange.Net.SharedApis;
using CryptoExchange.Net.Testing;
using NUnit.Framework;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Backpack.Net.UnitTests
{
    [TestFixture]
    public class SharedSocketSubscriptionTests
    {
        private static async Task<DataEvent<T>> ValidateSharedStreamAsync<T>(
            Func<BackpackSocketClient, Action<DataEvent<T>>, Task<WebSocketResult<UpdateSubscription>>> subscribe, string name, bool authenticated = false)
        {
            using var client = authenticated ? SocketSubscriptionTests.CreatePrivateClient() : new BackpackSocketClient();
            var tester = new SocketSubscriptionValidator<BackpackSocketClient>(client, "Subscriptions/Exchange", "wss://ws.backpack.exchange", "data");
            DataEvent<T> result = null;
            await tester.ValidateAsync<T>((c, handler) => subscribe(c, update =>
            {
                result = update;
                handler(update);
            }), name, skipUpdateValidation: true);
            return result;
        }

        [Test]
        public async Task ValidateSharedBalance()
        {
            var data = await ValidateSharedStreamAsync<SharedBalance[]>((client, handler) =>
                client.ExchangeApi.SharedApi.SubscribeToBalanceUpdatesAsync(new SubscribeBalancesRequest(), handler), "BalanceUpdate", true);
            Assert.That(data.Data.Single().Total, Is.EqualTo(14.34m));
            Assert.That(data.Data.Single().Asset, Is.EqualTo("SOL"));
        }

        [Test]
        public async Task ValidateSharedFuturesOrder()
        {
            var data = await ValidateSharedStreamAsync<SharedFuturesOrderUpdate[]>((client, handler) =>
                client.ExchangeApi.SharedApi.SubscribeToFuturesOrderUpdatesAsync(new SubscribeFuturesOrderRequest(), handler), "OrderUpdate", true);
            var order = data.Data.Single();
            Assert.That(order.Status, Is.EqualTo(SharedOrderStatus.Open));
            Assert.That(order.LastTrade.Id, Is.EqualTo("5000000001"));
            Assert.That(order.LastTrade.Fee, Is.EqualTo(0.05m));
            Assert.That(order.LastTrade.Role, Is.EqualTo(SharedRole.Maker));
            Assert.That(order.OrderType, Is.EqualTo(SharedOrderType.LimitMaker));
        }

        [Test]
        public async Task ValidateSharedSpotOrder()
        {
            var data = await ValidateSharedStreamAsync<SharedSpotOrderUpdate[]>((client, handler) =>
                client.ExchangeApi.SharedApi.SubscribeToSpotOrderUpdatesAsync(new SubscribeSpotOrderRequest(), handler), "SpotOrderUpdate", true);
            Assert.That(data.Data.Single().LastTrade, Is.Null);
            Assert.That(data.Data.Single().Side, Is.EqualTo(SharedOrderSide.Sell));
            Assert.That(data.Data.Single().OrderType, Is.EqualTo(SharedOrderType.Market));
        }

        [Test]
        public async Task ValidateSharedPosition()
        {
            var data = await ValidateSharedStreamAsync<SharedPosition[]>((client, handler) =>
                client.ExchangeApi.SharedApi.SubscribeToPositionUpdatesAsync(new SubscribePositionRequest(), handler), "PositionSnapshot", true);
            Assert.That(data.UpdateType, Is.EqualTo(SocketUpdateType.Snapshot));
            Assert.That(data.Data.Single().PositionSide, Is.EqualTo(SharedPositionSide.Short));
            Assert.That(data.Data.Single().PositionSizes.QuantityInBaseAsset, Is.EqualTo(2m));
        }

        [Test]
        public async Task ValidateSharedIncrementalOrderBook()
        {
            var symbol = new SharedSymbol(TradingMode.Spot, "SOL", "USDC");
            var data = await ValidateSharedStreamAsync<SharedIncrementalOrderBook>((client, handler) =>
                client.ExchangeApi.SharedApi.SubscribeToIncrementalOrderBookUpdatesAsync(new SubscribeOrderBookRequest(symbol), handler), "OrderBook");
            Assert.That(data.Data.StartSequenceNumber, Is.EqualTo(5000000000L));
            Assert.That(data.Data.SequenceNumber, Is.EqualTo(5000000005L));
        }

        [Test]
        public async Task ValidateSharedKline()
        {
            var symbol = new SharedSymbol(TradingMode.Spot, "SOL", "USDC");
            var data = await ValidateSharedStreamAsync<SharedKline>((client, handler) =>
                client.ExchangeApi.SharedApi.SubscribeToKlineUpdatesAsync(new SubscribeKlineRequest(symbol, SharedKlineInterval.OneMinute), handler), "Kline");
            Assert.That(data.Data.OpenPrice, Is.EqualTo(102m));
            Assert.That(data.Data.ClosePrice, Is.EqualTo(108m));
        }

        [Test]
        public async Task ValidateSharedTrade()
        {
            var symbol = new SharedSymbol(TradingMode.Spot, "SOL", "USDC");
            var data = await ValidateSharedStreamAsync<SharedTrade[]>((client, handler) =>
                client.ExchangeApi.SharedApi.SubscribeToTradeUpdatesAsync(new SubscribeTradeRequest(symbol), handler), "Trade");
            Assert.That(data.SequenceNumber, Is.EqualTo(5000000042L));
            Assert.That(data.Data.Single().Side, Is.EqualTo(SharedOrderSide.Sell));
        }

        [Test]
        public async Task ValidateSharedTicker()
        {
            var symbol = new SharedSymbol(TradingMode.Spot, "SOL", "USDC");
            var data = await ValidateSharedStreamAsync<SharedTicker>((client, handler) =>
                client.ExchangeApi.SharedApi.SubscribeToTickerUpdatesAsync(new SubscribeTickerRequest(symbol), handler), "Ticker");
            Assert.That(data.Data.Volumes.QuantityInQuoteAsset, Is.EqualTo(1501.6m));
            Assert.That(data.Data.LastPrice, Is.EqualTo(115.25m));
        }

        [Test]
        public async Task ValidateSharedMarkPrice()
        {
            var symbol = new SharedSymbol(TradingMode.PerpetualLinear, "SOL", "USDC");
            var data = await ValidateSharedStreamAsync<SharedMarkPrice>((client, handler) =>
                client.ExchangeApi.SharedApi.SubscribeToMarkPriceUpdatesAsync(new SubscribeMarkPriceRequest(symbol), handler), "MarkPrice");
            Assert.That(data.Data.MarkPrice, Is.EqualTo(140.5m));
        }

        [Test]
        public async Task ValidateSharedIndexPrice()
        {
            var symbol = new SharedSymbol(TradingMode.PerpetualLinear, "SOL", "USDC");
            var data = await ValidateSharedStreamAsync<SharedIndexPrice>((client, handler) =>
                client.ExchangeApi.SharedApi.SubscribeToIndexPriceUpdatesAsync(new SubscribeIndexPriceRequest(symbol), handler), "MarkPrice");
            Assert.That(data.Data.IndexPrice, Is.EqualTo(140.2m));
        }

        [Test]
        public async Task ValidateSharedFundingInfo()
        {
            var symbol = new SharedSymbol(TradingMode.PerpetualLinear, "SOL", "USDC");
            var data = await ValidateSharedStreamAsync<SharedFundingInfo>((client, handler) =>
                client.ExchangeApi.SharedApi.SubscribeToFundingInfoUpdatesAsync(new SubscribeFundingInfoRequest(symbol), handler), "MarkPrice");
            Assert.That(data.Data.FundingRate, Is.EqualTo(-0.00012m));
            Assert.That(data.Data.NextFundingTime, Is.EqualTo(DateTime.UnixEpoch.AddMilliseconds(1730246400000)));
        }
    }
}
