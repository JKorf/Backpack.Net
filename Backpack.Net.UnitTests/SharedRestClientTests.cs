using Backpack.Net.Clients;
using Backpack.Net.Interfaces.Clients;
using Backpack.Net.Interfaces.Clients.ExchangeApi;
using Backpack.Net.Objects.Options;
using CryptoExchange.Net.Objects;
using CryptoExchange.Net.SharedApis;
using CryptoExchange.Net.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using NUnit.Framework;
using System;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace Backpack.Net.UnitTests
{
    [TestFixture]
    public class SharedRestClientTests
    {
        private static readonly SharedSymbol Spot = new SharedSymbol(TradingMode.Spot, "SOL", "USDC");
        private static readonly SharedSymbol Perp = new SharedSymbol(TradingMode.PerpetualLinear, "SOL", "USDC");
        private static readonly DateTime Start = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc);

        private static async Task<HttpResult<T>> ValidateAsync<T>(string topic, string fixture,
            Func<IBackpackRestClientExchangeSharedApi, Task<HttpResult<T>>> call)
        {
            using var client = new BackpackRestClient(opts =>
            {
                opts.AutoTimestamp = false;
                opts.ApiCredentials = new BackpackCredentials(RestRequestTests.TestKey, RestRequestTests.TestSeed);
            });
            var tester = new RestRequestValidator<BackpackRestClient>(client, "Endpoints/Exchange/" + topic,
                "https://api.backpack.exchange", r => r.RequestHeaders.Contains("X-Signature"));
            HttpResult<T> result = null;
            await tester.ValidateAsync<T>(async c => result = await call(c.ExchangeApi.SharedApi), fixture, skipResponseValidation: true);
            return result;
        }

        [Test]
        public void ResolvesRestCapabilitiesByTradingMode()
        {
            using var services = new ServiceCollection().AddLogging().AddBackpack().BuildServiceProvider();
            var client = services.GetRequiredService<IBackpackSharedApiClient>();
            Assert.That(client.GetCapability<IGetTickerRest>(TradingMode.Spot), Is.Not.Null);
            Assert.That(client.GetCapability<IGetMarkPriceRest>(TradingMode.PerpetualLinear), Is.Not.Null);
            Assert.That(client.GetCapability<IGetMarkPriceRest>(TradingMode.Spot), Is.Null);
            Assert.That(client.GetCapability<IPlaceFuturesOrderRest>(TradingMode.PerpetualInverse), Is.Null);
            Assert.That(client.GetCapability<IGetAllAssetsRest>(TradingMode.Spot), Is.Not.Null);
            Assert.That(client.GetCapability<IGetAssetRest>(TradingMode.Spot), Is.Null);
            Assert.That(client.GetCapability<IGetBookTickerRest>(TradingMode.Spot), Is.Null);
            Assert.That(client.GetCapability<IGetSpotTriggerOrderRest>(TradingMode.Spot), Is.Null);
            Assert.That(client.GetCapability<ICloseFullPositionRest>(TradingMode.PerpetualLinear), Is.Null);
            Assert.That(client.Rest.Discover(), Is.Not.Null);
        }

        [Test]
        public async Task GetSpotSymbols()
        {
            var result = await ValidateAsync("ExchangeData", "GetSymbols", api => api.GetSpotSymbolsAsync(new GetSymbolsRequest()));
            Assert.That(result.Data.Single().QuantityStep, Is.EqualTo(0.1m));
        }

        [Test]
        public async Task GetFuturesSymbols()
        {
            var result = await ValidateAsync("Shared", "GetFuturesSymbols", api => api.GetFuturesSymbolsAsync(new GetSymbolsRequest()));
            Assert.That(result.Data.Single().PriceStep, Is.EqualTo(0.01m));
            Assert.That(result.Data.Single().Trading, Is.True);
        }

        [Test]
        public async Task GetTicker()
        {
            var result = await ValidateAsync("Shared", "GetTicker", api => api.GetTickerAsync(new GetTickerRequest(Spot)));
            Assert.That(result.Data.ChangePercentage, Is.EqualTo(-1.25m));
            Assert.That(result.Data.LastPrice, Is.Null);
        }

        [Test]
        public async Task GetOrderBook()
        {
            var result = await ValidateAsync("ExchangeData", "GetOrderBook", api => api.GetOrderBookAsync(new GetOrderBookRequest(Spot, 5)));
            Assert.That(result.Data.SequenceNumber, Is.EqualTo(4884123737L));
        }

        [Test]
        public async Task GetRecentTrades()
        {
            var result = await ValidateAsync("ExchangeData", "GetRecentTrades", api => api.GetRecentTradesAsync(new GetRecentTradesRequest(Spot, 1)));
            Assert.That(result.Data.Single().Side, Is.EqualTo(SharedOrderSide.Buy));
        }

        [Test]
        public async Task GetKlines()
        {
            var result = await ValidateAsync("Shared", "GetKlines", api => api.GetKlinesAsync(new GetKlinesRequest(Spot, SharedKlineInterval.OneHour, Start, Start.AddHours(2), 1)));
            Assert.That(result.Data.Single().ClosePrice, Is.EqualTo(143m));
            Assert.That(result.NextPageRequest.StartTime, Is.EqualTo(Start.AddHours(1)));
        }

        [Test]
        public async Task GetMarkPrice()
        {
            var result = await ValidateAsync("ExchangeData", "GetMarkPrices", api => api.GetMarkPriceAsync(new GetMarkPriceRequest(Perp)));
            Assert.That(result.Data.MarkPrice, Is.EqualTo(55.12m));
        }

        [Test]
        public async Task GetIndexPrice()
        {
            var result = await ValidateAsync("ExchangeData", "GetMarkPrices", api => api.GetIndexPriceAsync(new GetIndexPriceRequest(Perp)));
            Assert.That(result.Data.IndexPrice, Is.EqualTo(55.15220576m));
        }

        [Test]
        public async Task GetFundingInfo()
        {
            var result = await ValidateAsync("ExchangeData", "GetMarkPrices", api => api.GetFundingInfoAsync(new GetFundingInfoRequest(Perp)));
            Assert.That(result.Data.FundingRate, Is.EqualTo(-0.0000125m));
        }

        [Test]
        public async Task GetOpenInterest()
        {
            var result = await ValidateAsync("ExchangeData", "GetOpenInterest", api => api.GetOpenInterestAsync(new GetOpenInterestRequest(Perp)));
            Assert.That(result.Data.OpenInterests.QuantityInContracts, Is.EqualTo(88883.26m));
        }

        [Test]
        public async Task GetFundingRateHistory()
        {
            var result = await ValidateAsync("ExchangeData", "GetFundingRates", api => api.GetFundingRateHistoryAsync(new GetFundingRateHistoryRequest(Perp, limit: 1), new PageRequest { Offset = 2 }));
            Assert.That(result.NextPageRequest.Offset, Is.EqualTo(3));
        }

        [Test]
        public async Task GetFees()
        {
            var result = await ValidateAsync("Account", "GetAccount", api => api.GetFeesAsync(new GetFeeRequest(Perp)));
            Assert.That(result.Data.MakerFee, Is.EqualTo(-0.001m));
            Assert.That(result.Data.TakerFee, Is.EqualTo(0.035m));
        }

        [Test]
        public async Task GetLeverage()
        {
            var result = await ValidateAsync("Account", "GetAccount", api => api.GetLeverageAsync(new GetLeverageRequest(Perp)));
            Assert.That(result.Data.Leverage, Is.EqualTo(3.5m));
        }

        [Test]
        public async Task GetBalances()
        {
            var result = await ValidateAsync("Account", "GetBalances", api => api.GetBalancesAsync(new GetBalancesRequest(TradingMode.Spot)));
            Assert.That(result.Data.Single(x => x.Asset == "SOL").Total, Is.EqualTo(1.37m));
        }

        [Test]
        public async Task GetDepositAddresses()
        {
            var result = await ValidateAsync("Account", "GetDepositAddress", api => api.GetDepositAddressesAsync(new GetDepositAddressesRequest("SOL", "NewChain-v2")));
            Assert.That(result.Data.Single().Address, Is.EqualTo("test-address"));
        }

        [Test]
        public async Task GetDepositHistory()
        {
            var result = await ValidateAsync("Shared", "GetDeposits", api => api.GetDepositHistoryAsync(new GetDepositsRequest("BTC", limit: 1), new PageRequest { Offset = 2 }));
            Assert.That(result.Data, Is.Empty);
            Assert.That(result.NextPageRequest.Offset, Is.EqualTo(3));
        }

        [Test]
        public async Task GetUserFundingHistory()
        {
            var result = await ValidateAsync("Account", "GetFundingPayments", api => api.GetUserFundingHistoryAsync(new GetUserFundingHistoryRequest(Perp, limit: 20), new PageRequest { Offset = 2 }));
            Assert.That(result.Data.Single().Fee, Is.EqualTo(-0.1234m));
        }

        [Test]
        public async Task GetPositions()
        {
            var result = await ValidateAsync("Trading", "GetOpenPositions", api => api.GetPositionsAsync(new GetPositionsRequest(Perp)));
            Assert.That(result.Data.Single().PositionSide, Is.EqualTo(SharedPositionSide.Short));
            Assert.That(result.Data.Single().PositionSizes.QuantityInBaseAsset, Is.EqualTo(1.25m));
        }

        [Test]
        public async Task GetSpotOrder()
        {
            var result = await ValidateAsync("Trading", "GetOpenOrder", api => api.GetSpotOrderAsync(new GetOrderRequest(Spot, "28")));
            Assert.That(result.Data.OrderType, Is.EqualTo(SharedOrderType.LimitMaker));
            Assert.That(result.Data.ClientOrderId, Is.EqualTo("4000000000"));
        }

        [Test]
        public async Task CancelSpotOrderByClientOrderId()
        {
            var result = await ValidateAsync("Trading", "CancelOrder", api => api.CancelSpotOrderByClientOrderIdAsync(new CancelOrderRequest(Spot, "4000000000")));
            Assert.That(result.Data.Id, Is.EqualTo("28"));
        }

        [Test]
        public async Task GetFuturesUserTradeHistory()
        {
            var result = await ValidateAsync("Shared", "GetUserTrades", api => api.GetFuturesUserTradeHistoryAsync(new GetUserTradesRequest(Perp, limit: 1, direction: DataDirection.Ascending), new PageRequest { Offset = 2 }));
            Assert.That(result.Data.Single().Id, Is.EqualTo("6000000000"));
            Assert.That(result.Data.Single().Role, Is.EqualTo(SharedRole.Maker));
        }

        [Test]
        public async Task PlaceSpotOrder()
        {
            var result = await ValidateAsync("Shared", "PlaceSpotOrder", api => api.PlaceSpotOrderAsync(new PlaceSpotOrderRequest(Spot, SharedOrderSide.Buy, SharedOrderType.LimitMaker,
                SharedQuantity.Base(1.5m), 141.25m, clientOrderId: "4000000000")));
            Assert.That(result.Data.Id, Is.EqualTo("28"));
        }

        [Test]
        public async Task PlaceFuturesOrder()
        {
            var result = await ValidateAsync("Shared", "PlaceFuturesOrder", api => api.PlaceFuturesOrderAsync(new PlaceFuturesOrderRequest(Perp, SharedOrderSide.Sell, SharedOrderType.Market,
                SharedQuantity.Base(3), reduceOnly: true)));
            Assert.That(result.Data.Id, Is.EqualTo("29"));
        }

        [Test]
        public async Task AcceptedCancellationRetainsOrderId()
        {
            using var client = CreateClient(_ => new HttpResponseMessage(HttpStatusCode.Accepted));
            var result = await client.ExchangeApi.SharedApi.CancelSpotOrderAsync(new CancelOrderRequest(Spot, "28"));
            Assert.That(result.Success, Is.True, result.Error?.ToString());
            Assert.That(result.ResponseStatusCode, Is.EqualTo(HttpStatusCode.Accepted));
            Assert.That(result.Data.Id, Is.EqualTo("28"));
        }

        [Test]
        public async Task MissingOpenOrderFallsBackToHistory()
        {
            using var client = CreateClient(request => request.RequestUri.AbsolutePath == "/api/v1/order"
                ? new HttpResponseMessage(HttpStatusCode.NotFound) { Content = new StringContent("""{"code":"RESOURCE_NOT_FOUND","message":"Order not found"}""") }
                : new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent("""[{"id":"28","symbol":"SOL_USDC","status":"Expired","side":"Bid","orderType":"Limit"}]""") });
            var result = await client.ExchangeApi.SharedApi.GetSpotOrderAsync(new GetOrderRequest(Spot, "28"));
            Assert.That(result.Success, Is.True, result.Error?.ToString());
            Assert.That(result.Data.Status, Is.EqualTo(SharedOrderStatus.Canceled));
        }

        [Test]
        public async Task RejectsInvalidRequestsLocally()
        {
            var calls = 0;
            using var client = CreateClient(_ =>
            {
                calls++;
                return new HttpResponseMessage(HttpStatusCode.BadRequest);
            });
            var api = client.ExchangeApi.SharedApi;
            Assert.That((await api.GetKlinesAsync(new GetKlinesRequest(Spot, SharedKlineInterval.OneHour, limit: 0))).Success, Is.False);
            Assert.That((await api.GetFundingRateHistoryAsync(new GetFundingRateHistoryRequest(Perp), new PageRequest { Offset = -1 })).Success, Is.False);
            Assert.That((await api.CancelSpotOrderByClientOrderIdAsync(new CancelOrderRequest(Spot, "4294967296"))).Success, Is.False);
            Assert.That((await api.PlaceFuturesOrderAsync(new PlaceFuturesOrderRequest(Perp, SharedOrderSide.Buy, SharedOrderType.Market,
                SharedQuantity.Base(1), leverage: 3))).Success, Is.False);
            Assert.That((await api.PlaceMultipleSpotOrdersAsync(new PlaceMultipleSpotOrdersRequest([
                new PlaceSpotOrderRequest(Spot, SharedOrderSide.Buy, SharedOrderType.Market, SharedQuantity.Base(1)),
                new PlaceSpotOrderRequest(Perp, SharedOrderSide.Buy, SharedOrderType.Market, SharedQuantity.Base(1))]))).Success, Is.False);
            Assert.That(calls, Is.Zero);
        }

        private static BackpackRestClient CreateClient(Func<HttpRequestMessage, HttpResponseMessage> respond)
            => new BackpackRestClient(new HttpClient(new StubHandler(respond)), null, Options.Create(new BackpackRestOptions
            {
                AutoTimestamp = false,
                ApiCredentials = new BackpackCredentials(RestRequestTests.TestKey, RestRequestTests.TestSeed)
            }));

        private sealed class StubHandler(Func<HttpRequestMessage, HttpResponseMessage> respond) : HttpMessageHandler
        {
            protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
                => Task.FromResult(respond(request));
        }

        [Test]
        public async Task PlaceMultipleFuturesOrders()
        {
            var result = await ValidateAsync("Trading", "PlaceMultipleOrders", api => api.PlaceMultipleFuturesOrdersAsync(new PlaceMultipleFuturesOrdersRequest([
                new PlaceFuturesOrderRequest(Perp, SharedOrderSide.Buy, SharedOrderType.Limit, SharedQuantity.Base(1), 141),
                new PlaceFuturesOrderRequest(Perp, SharedOrderSide.Sell, SharedOrderType.Limit, SharedQuantity.Base(1), 145)])));
            Assert.That(result.Data[0].Data.Id, Is.EqualTo("28"));
            Assert.That(result.Data[1].Error.ErrorCode, Is.EqualTo("INSUFFICIENT_FUNDS"));
        }
    }
}
