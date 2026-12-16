using Backpack.Net.Clients;
using Backpack.Net.Clients.MessageHandlers;
using Backpack.Net.Enums;
using Backpack.Net.Objects.Models;
using Backpack.Net.Objects.Options;
using Microsoft.Extensions.Options;
using CryptoExchange.Net.Objects;
using CryptoExchange.Net.Testing;
using NUnit.Framework;
using System;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace Backpack.Net.UnitTests
{
    [TestFixture]
    public class RestRequestTests
    {
        // Deterministic test key pair, never used for a live account.
        internal const string TestKey = "iojj3XQJ8ZX9UtstPLpdcspnCb8dlBIb83SIAbQPb1w=";
        internal const string TestSeed = "AQEBAQEBAQEBAQEBAQEBAQEBAQEBAQEBAQEBAQEBAQE=";

        [Test]
        public async Task ValidateAccountCalls()
        {
            using var client = new BackpackRestClient(opts =>
            {
                opts.AutoTimestamp = false;
                opts.ApiCredentials = new BackpackCredentials(TestKey, TestSeed);
            });
            var tester = new RestRequestValidator<BackpackRestClient>(client, "Endpoints/Exchange/Account", "https://api.backpack.exchange", IsAuthenticated);
            await tester.ValidateAsync(c => c.ExchangeApi.Account.GetAccountAsync(), "GetAccount");
            await tester.ValidateAsync(async c =>
            {
                var result = await c.ExchangeApi.Account.UpdateAccountAsync(true, false, true, 3.5m);
                using var body = JsonDocument.Parse(result.RequestBody!);
                Assert.That(body.RootElement.GetProperty("leverageLimit").GetString(), Is.EqualTo("3.5"));
                Assert.That(body.RootElement.GetProperty("autoLend").GetBoolean(), Is.False);
                return result;
            }, "UpdateAccount");
            await tester.ValidateAsync(async c =>
            {
                var result = await c.ExchangeApi.Account.UpdateAccountAsync(autoLend: false);
                Assert.That(result.RequestBody, Is.EqualTo("{\"autoLend\":false}"));
                return result;
            }, "UpdateAccountPartial");
            await tester.ValidateAsync(c => c.ExchangeApi.Account.GetMaxBorrowQuantityAsync("SOL"), "GetMaxBorrowQuantity");
            await tester.ValidateAsync(c => c.ExchangeApi.Account.GetMaxOrderQuantityAsync(
                "SOL_USDC", OrderSide.Buy, 123.45m, false, true, false, true), "GetMaxOrderQuantity");
            await tester.ValidateAsync(async c =>
            {
                var result = await c.ExchangeApi.Account.GetMaxOrderQuantityAsync("SOL_USDC", OrderSide.Sell);
                Assert.That(result.RequestUrl, Does.Not.Contain("price="));
                Assert.That(result.Data.Price, Is.Null);
                return result;
            }, "GetMaxOrderQuantityMarket");
            await tester.ValidateAsync(c => c.ExchangeApi.Account.GetMaxWithdrawalQuantityAsync("SOL", false, true), "GetMaxWithdrawalQuantity");
            await tester.ValidateAsync(async c =>
            {
                var result = await c.ExchangeApi.Account.GetFundingPaymentsAsync("SOL_USDC_PERP", SortDirection.Descending, 20, 2);
                var payment = result.Data.Single();
                Assert.That(payment.Quantity, Is.EqualTo(-0.1234m));
                Assert.That(payment.IntervalEndTimestamp, Is.EqualTo(new DateTime(2025, 1, 1, 4, 0, 0)));
                Assert.That(payment.SubAccountId, Is.Null);
                return result;
            }, "GetFundingPayments");
        }

        [Test]
        public async Task ValidateBorrowLendCalls()
        {
            using var client = new BackpackRestClient(opts =>
            {
                opts.AutoTimestamp = false;
                opts.ApiCredentials = new BackpackCredentials(TestKey, TestSeed);
            });
            var tester = new RestRequestValidator<BackpackRestClient>(client, "Endpoints/Exchange/Account", "https://api.backpack.exchange", IsAuthenticated);
            await tester.ValidateAsync(async c =>
            {
                var result = await c.ExchangeApi.Account.GetBorrowLendPositionsAsync();
                var position = result.Data.Single();
                Assert.That(position.NetQuantity, Is.EqualTo(-12.5m));
                Assert.That(position.MmfFunction.Base, Is.EqualTo(0.025m));
                return result;
            }, "GetBorrowLendPositions");
            await tester.ValidateAsync(async c =>
            {
                var result = await c.ExchangeApi.Account.GetEstimatedLiquidationPriceAsync("SOL", BorrowLendSide.Borrow, 12.5m, 4);
                var query = new Uri(result.RequestUrl!).Query.TrimStart('?').Split('&');
                Assert.That(query, Does.Contain("subaccountId=4"));
                var borrow = query.Single(x => x.StartsWith("borrow="))["borrow=".Length..];
                using var payload = JsonDocument.Parse(Convert.FromBase64String(Uri.UnescapeDataString(borrow)));
                Assert.That(payload.RootElement.GetProperty("symbol").GetString(), Is.EqualTo("SOL"));
                Assert.That(payload.RootElement.GetProperty("side").GetString(), Is.EqualTo("Borrow"));
                Assert.That(payload.RootElement.GetProperty("quantity").GetString(), Is.EqualTo("12.5"));
                Assert.That(result.Data.LiquidationPrice, Is.EqualTo(200.25m));
                return result;
            }, "GetEstimatedLiquidationPrice");
            await tester.ValidateAsync(c => c.ExchangeApi.Account.ExecuteBorrowLendAsync("SOL", BorrowLendSide.Lend, 12.5m), "ExecuteBorrowLend");
            var start = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc);
            await tester.ValidateAsync(async c =>
            {
                var result = await c.ExchangeApi.Account.GetBorrowHistoryAsync("SOL", "pos-1", BorrowLendEventType.BorrowRepay,
                    [BorrowLendSource.Manual, BorrowLendSource.SpotMargin], SortDirection.Descending, start, start.AddDays(1), 20, 2);
                Assert.That(result.Data.Single().EventType, Is.EqualTo(BorrowLendEventType.BorrowRepay));
                Assert.That(result.Data.Single().SpotMarginOrderId, Is.Null);
                return result;
            }, "GetBorrowHistory");
            await tester.ValidateAsync(async c =>
            {
                var result = await c.ExchangeApi.Account.GetInterestHistoryAsync("SOL_USDC", "pos-1", "SOL",
                    InterestPaymentSource.BorrowLend, SortDirection.Descending, 20, 2);
                var payment = result.Data.Single();
                Assert.That(payment.Asset, Is.EqualTo("SOL"));
                Assert.That(payment.Symbol, Is.EqualTo("SOL_USDC"));
                Assert.That(payment.PaymentType, Is.EqualTo(InterestPaymentType.Borrow));
                return result;
            }, "GetInterestHistory");
            await tester.ValidateAsync(async c =>
            {
                var result = await c.ExchangeApi.Account.GetBorrowPositionHistoryAsync("SOL", BorrowLendSide.Borrow,
                    PositionState.Closed, SortDirection.Descending, 20, 2);
                Assert.That(result.Data.Single().AverageInterestRate, Is.EqualTo(0.015m));
                Assert.That(result.Data.Single().Source, Is.EqualTo(BorrowLendSource.SpotMargin));
                return result;
            }, "GetBorrowPositionHistory");
        }

        [Test]
        public async Task ValidateCapitalCalls()
        {
            using var client = new BackpackRestClient(opts =>
            {
                opts.AutoTimestamp = false;
                opts.ApiCredentials = new BackpackCredentials(TestKey, TestSeed);
                opts.ReceiveWindow = TimeSpan.FromMilliseconds(12500);
            });
            var tester = new RestRequestValidator<BackpackRestClient>(client, "Endpoints/Exchange/Account", "https://api.backpack.exchange",
                result => IsAuthenticated(result, "12500"));
            var start = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc);
            var end = start.AddDays(1);

            await tester.ValidateAsync(c => c.ExchangeApi.Account.ConvertDustAsync("SOL"), "ConvertDust");
            await tester.ValidateAsync(async c =>
            {
                var result = await c.ExchangeApi.Account.ConvertDustAsync();
                Assert.That(result.RequestBody, Is.EqualTo("{}"));
                return result;
            }, "ConvertDustAll");
            await tester.ValidateAsync(async c =>
            {
                var result = await c.ExchangeApi.Account.GetBalancesAsync();
                Assert.That(result.Success, Is.True, result.Error?.ToString());
                Assert.That(result.Data, Is.EquivalentTo(new[]
                {
                    new BackpackBalance { Asset = "SOL", Available = 1.25m, Locked = 0.1m, Staked = 0.02m },
                    new BackpackBalance { Asset = "USDC", Available = 20.01m }
                }));
                return result;
            }, "GetBalances", skipResponseValidation: true);
            await tester.ValidateAsync(c => c.ExchangeApi.Account.GetCollateralAsync(), "GetCollateral");
            await tester.ValidateAsync(c => c.ExchangeApi.Account.GetDepositsAsync("tx-1", false, start, end, 20, 2), "GetDeposits");
            await tester.ValidateAsync(c => c.ExchangeApi.Account.GetDepositAddressAsync("NewChain-v2"), "GetDepositAddress");
            await tester.ValidateAsync(async c =>
            {
                var result = await c.ExchangeApi.Account.GetWithdrawalsAsync(7, "client-1", start, end, 20, 2);
                Assert.That(result.Success, Is.True, result.Error?.ToString());
                Assert.That(result.Data[0].Network, Is.EqualTo("NewChain-v2"));
                return result;
            }, "GetWithdrawals");
            await tester.ValidateAsync(async c =>
            {
                var recipient = new BackpackWithdrawalRecipientInformation(8) { SanctionsRepresentation = false };
                var result = await c.ExchangeApi.Account.WithdrawAsync("USDC", 12.34m, "test-address", "Solana",
                    "client-1", "000001", false, true, recipient);
                Assert.That(result.Success, Is.True, result.Error?.ToString());
                using var body = JsonDocument.Parse(result.RequestBody!);
                Assert.That(body.RootElement.GetProperty("quantity").GetString(), Is.EqualTo("12.34"));
                Assert.That(body.RootElement.GetProperty("autoBorrow").GetBoolean(), Is.False);
                Assert.That(body.RootElement.GetProperty("autoLendRedeem").GetBoolean(), Is.True);
                var info = body.RootElement.GetProperty("recipientInformation");
                Assert.That(info.GetProperty("withdrawal_address_id").GetInt32(), Is.EqualTo(8));
                Assert.That(info.GetProperty("sanctions_representation").GetBoolean(), Is.False);
                Assert.That(info.TryGetProperty("withdrawal_purpose", out _), Is.False);
                return result;
            }, "Withdraw");
            await tester.ValidateAsync(c => c.ExchangeApi.Account.GetDustConversionHistoryAsync(
                "SOL", 5000000000L, SortDirection.Descending, 20, 2), "GetDustConversionHistory");
            await tester.ValidateAsync(c => c.ExchangeApi.Account.GetSettlementHistoryAsync(
                SettlementSourceFilter.FundingPayment, SortDirection.Ascending, start, end, 20, 2), "GetSettlementHistory");
        }

        [Test]
        public async Task ValidateTradingCalls()
        {
            using var client = new BackpackRestClient(opts =>
            {
                opts.AutoTimestamp = false;
                opts.ApiCredentials = new BackpackCredentials(TestKey, TestSeed);
                opts.BrokerId = "42";
                opts.BrokerKey = "test-key";
            });
            var tester = new RestRequestValidator<BackpackRestClient>(client, "Endpoints/Exchange/Trading", "https://api.backpack.exchange", IsAuthenticated);
            await tester.ValidateAsync(c => c.ExchangeApi.Trading.GetOpenOrderAsync("SOL_USDC", "28"), "GetOpenOrder");
            await tester.ValidateAsync(async c =>
            {
                var result = await c.ExchangeApi.Trading.PlaceOrderAsync("SOL_USDC", OrderSide.Buy, OrderType.Limit, 1.5m, 141.25m,
                    clientId: 4000000000, timeInForce: TimeInForce.GoodTillCanceled, postOnly: true,
                    selfTradePrevention: SelfTradePrevention.RejectTaker, autoBorrow: false, autoBorrowRepay: true,
                    autoLend: true, autoLendRedeem: false, stopLossTriggerBy: TriggerPriceType.MarkPrice,
                    stopLossTriggerPrice: 120, stopLossLimitPrice: 115, takeProfitTriggerBy: TriggerPriceType.LastPrice,
                    takeProfitTriggerPrice: 155, takeProfitLimitPrice: 160);
                Assert.That(result.Success, Is.True, result.Error?.ToString());
                Assert.That(result.RequestHeaders!.GetValues("X-BROKER-KEY").Single(), Is.EqualTo("test-key"));
                using var body = JsonDocument.Parse(result.RequestBody!);
                Assert.That(body.RootElement.GetProperty("clientId").GetInt64(), Is.EqualTo(4000000000));
                Assert.That(body.RootElement.GetProperty("postOnly").GetBoolean(), Is.True);
                Assert.That(body.RootElement.GetProperty("price").GetString(), Is.EqualTo("141.25"));
                return result;
            }, "PlaceOrder");
            await tester.ValidateAsync(c => c.ExchangeApi.Trading.PlaceOrderAsync("SOL_USDC", OrderSide.Sell, OrderType.Market,
                quoteQuantity: 12.3m, slippageTolerance: 0.3m, slippageToleranceType: SlippageToleranceType.Percent), "PlaceOrderMarket");
            await tester.ValidateAsync(c => c.ExchangeApi.Trading.CancelOrderAsync("SOL_USDC", clientId: 4000000000), "CancelOrder");
            await tester.ValidateAsync(async c =>
            {
                var orders = new[]
                {
                    new BackpackOrderRequest("SOL_USDC_PERP", OrderSide.Buy, OrderType.Limit) { Quantity = 12, Price = 141 },
                    new BackpackOrderRequest("SOL_USDC_PERP", OrderSide.Buy, OrderType.Limit) { Quantity = 11, Price = 140 }
                };
                var result = await c.ExchangeApi.Trading.PlaceMultipleOrdersAsync(orders);
                Assert.That(result.Success, Is.True, result.Error?.ToString());
                Assert.That(result.RequestHeaders!.GetValues("X-BROKER-ID").Single(), Is.EqualTo("42"));
                Assert.That(result.RequestHeaders.Contains("X-BROKER-KEY"), Is.False);
                using var body = JsonDocument.Parse(result.RequestBody!);
                Assert.That(body.RootElement.GetArrayLength(), Is.EqualTo(2));
                Assert.That(body.RootElement[0].GetProperty("price").GetString(), Is.EqualTo("141"));
                Assert.That(body.RootElement[1].GetProperty("quantity").GetString(), Is.EqualTo("11"));
                Assert.That(result.Data[0].Success, Is.True);
                Assert.That(result.Data[0].Data.Id, Is.EqualTo("28"));
                Assert.That(result.Data[1].Error?.ErrorCode, Is.EqualTo("INSUFFICIENT_FUNDS"));
                return result;
            }, "PlaceMultipleOrders", skipResponseValidation: true);
            await tester.ValidateAsync(c => c.ExchangeApi.Trading.GetOpenOrdersAsync(SymbolType.Spot, "SOL_USDC"), "GetOpenOrders");
            await tester.ValidateAsync(c => c.ExchangeApi.Trading.CancelAllOrdersAsync("SOL_USDC", CancelOrderType.RestingLimitOrder), "CancelAllOrders");
            var start = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc);
            await tester.ValidateAsync(c => c.ExchangeApi.Trading.GetUserTradesAsync(SymbolType.Spot, "SOL_USDC", "28", "29",
                TradeType.User, AssetClass.Crypto, SortDirection.Descending, start, start.AddDays(1), 20, 2), "GetUserTrades");
            await tester.ValidateAsync(c => c.ExchangeApi.Trading.GetOrderHistoryAsync(SymbolType.Spot, "SOL_USDC", "28", "29",
                AssetClass.Crypto, SortDirection.Descending, 20, 2), "GetOrderHistory");
            await tester.ValidateAsync(async c =>
            {
                var result = await c.ExchangeApi.Trading.GetOpenPositionsAsync(SymbolType.Perpetual, "SOL_USDC_PERP");
                var position = result.Data.Single();
                Assert.That(position.NetQuantity, Is.EqualTo(-1.25m));
                Assert.That(position.ImfFunction.Factor, Is.EqualTo(0.001m));
                Assert.That(position.UnrealizedPnl, Is.EqualTo(-2.1875m));
                return result;
            }, "GetOpenPositions");
            await tester.ValidateAsync(async c =>
            {
                var result = await c.ExchangeApi.Trading.GetPositionHistoryAsync([SymbolType.Perpetual, SymbolType.Dated],
                    "SOL_USDC_PERP", PositionState.Open, SortDirection.Ascending, 20, 2);
                Assert.That(new Uri(result.RequestUrl!).Query.TrimStart('?').Split('&'), Is.EquivalentTo(new[]
                {
                    "marketType=PERP", "marketType=DATED", "symbol=SOL_USDC_PERP", "state=Open", "sortDirection=Asc", "limit=20", "offset=2"
                }));
                var position = result.Data.Single();
                Assert.That(position.State, Is.EqualTo(PositionState.Open));
                Assert.That(position.OpenedAt, Is.Not.Null);
                Assert.That(position.ClosedAt, Is.Null);
                Assert.That(position.ClosingPrice, Is.Null);
                return result;
            }, "GetPositionHistory");
        }

        [Test]
        public async Task ValidateOrderArguments()
        {
            using var client = new BackpackRestClient();
            var trading = client.ExchangeApi.Trading;
            Assert.That((await trading.GetOpenOrderAsync("SOL_USDC")).Error, Is.TypeOf<ArgumentError>());
            Assert.That((await trading.CancelOrderAsync("SOL_USDC", "28", 42)).Error, Is.TypeOf<ArgumentError>());
            Assert.That((await trading.PlaceMultipleOrdersAsync([])).Error, Is.TypeOf<ArgumentError>());
            var order = new BackpackOrderRequest("SOL_USDC", OrderSide.Sell, OrderType.Market) { Quantity = 1 };
            Assert.That((await trading.PlaceMultipleOrdersAsync(Enumerable.Repeat(order, 51))).Error, Is.TypeOf<ArgumentError>());
        }

        [Test]
        public async Task CancellationCanBeAcceptedWithoutOrderData()
        {
            using var http = new HttpClient(new AcceptedCancellationHandler());
            using var client = new BackpackRestClient(http, null, Options.Create(new BackpackRestOptions
            {
                AutoTimestamp = false,
                ApiCredentials = new BackpackCredentials(TestKey, TestSeed)
            }));
            var single = await client.ExchangeApi.Trading.CancelOrderAsync("SOL_USDC", "28");
            Assert.That(single.Success, Is.True, single.Error?.ToString());
            Assert.That(single.ResponseStatusCode, Is.EqualTo(HttpStatusCode.Accepted));
            Assert.That(single.Data, Is.Null);
            var all = await client.ExchangeApi.Trading.CancelAllOrdersAsync();
            Assert.That(all.Success, Is.True, all.Error?.ToString());
            Assert.That(all.ResponseStatusCode, Is.EqualTo(HttpStatusCode.Accepted));
            Assert.That(all.Data, Is.Null);
        }

        private sealed class AcceptedCancellationHandler : HttpMessageHandler
        {
            protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
                => Task.FromResult(new HttpResponseMessage(HttpStatusCode.Accepted));
        }

        [Test]
        public async Task ValidateExchangeDataCalls()
        {
            var client = new BackpackRestClient(opts =>
            {
                opts.AutoTimestamp = false;
                opts.ApiCredentials = new BackpackCredentials("123", "456");
            });
            var tester = new RestRequestValidator<BackpackRestClient>(client, "Endpoints/Exchange/ExchangeData", "https://api.backpack.exchange", IsAuthenticated);
            await tester.ValidateAsync(client => client.ExchangeApi.ExchangeData.GetAssetsAsync("NL"), "GetAssets");
            await tester.ValidateAsync(client => client.ExchangeApi.ExchangeData.GetCollateralAsync(), "GetCollateral");
            await tester.ValidateAsync(client => client.ExchangeApi.ExchangeData.GetBorrowLendSymbolsAsync(), "GetBorrowLendSymbols");
            await tester.ValidateAsync(client => client.ExchangeApi.ExchangeData.GetBorrowLendHistoryAsync(BorrowLendInterval.OneDay, "SOL"), "GetBorrowLendHistory");
            await tester.ValidateAsync(client => client.ExchangeApi.ExchangeData.GetApyRatesAsync(1), "GetApyRates");
            await tester.ValidateAsync(async client =>
            {
                var result = await client.ExchangeApi.ExchangeData.GetStockSessionsAsync();
                Assert.That(result.Success, Is.True, result.Error?.ToString());
                Assert.That(result.Data[0].StartWeekday, Is.EqualTo(IsoWeekday.Monday));
                return result;
            }, "GetStockSessions");
            await tester.ValidateAsync(async client =>
            {
                var result = await client.ExchangeApi.ExchangeData.GetStockHolidaysAsync();
                Assert.That(result.Success, Is.True, result.Error?.ToString());
                Assert.That(result.Data[1].StartTime, Is.Null);
                return result;
            }, "GetStockHolidays");
            await tester.ValidateAsync(client => client.ExchangeApi.ExchangeData.GetSecuritiesAsync(), "GetSecurities");
            await tester.ValidateAsync(client => client.ExchangeApi.ExchangeData.GetStockIndicativeQuoteAsync("AAPL", OrderSide.Buy, 1.25m), "GetStockIndicativeQuote");
            await tester.ValidateAsync(async client =>
            {
                var result = await client.ExchangeApi.ExchangeData.GetStockIndicativeQuoteAsync("AAPL", OrderSide.Sell, 0.00000001m);
                Assert.That(result.Success, Is.True, result.Error?.ToString());
                Assert.That(result.Data.Available, Is.False);
                Assert.That(result.Data.Reason, Is.EqualTo(QuoteUnavailableReason.QuantityBelowMinimum));
                Assert.That(result.Data.Price, Is.Null);
                return result;
            }, "GetStockIndicativeQuoteUnavailable");
            await tester.ValidateAsync(client => client.ExchangeApi.ExchangeData.GetStockCorporateActionsAsync("AON"), "GetStockCorporateActions");
            await tester.ValidateAsync(client => client.ExchangeApi.ExchangeData.GetSystemStatusAsync(), "GetSystemStatus");
            await tester.ValidateAsync(client => client.ExchangeApi.ExchangeData.PingAsync(), "Ping");
            await tester.ValidateAsync(async client =>
            {
                var result = await client.ExchangeApi.ExchangeData.GetServerTimeAsync();
                Assert.That(result.Success, Is.True, result.Error?.ToString());
                Assert.That(result.Data, Is.EqualTo(DateTimeOffset.FromUnixTimeMilliseconds(1797415705698).UtcDateTime));
                return result;
            }, "GetServerTime", skipResponseValidation: true);
            await tester.ValidateAsync(client => client.ExchangeApi.ExchangeData.GetWalletsAsync(), "GetWallets");
            await tester.ValidateAsync(client => client.ExchangeApi.ExchangeData.GetRecentTradesAsync("SOL_USDC", 1), "GetRecentTrades");
            await tester.ValidateAsync(client => client.ExchangeApi.ExchangeData.GetHistoricalTradesAsync("SOL_USDC", 1, 2), "GetHistoricalTrades");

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
            await tester.ValidateAsync(async client =>
            {
                var result = await client.ExchangeApi.ExchangeData.GetTickersAsync();
                Assert.That(result.Success, Is.True, result.Error?.ToString());
                Assert.That(new Uri(result.RequestUrl!).Query, Is.Empty);
                var ticker = result.Data[0];
                Assert.That(ticker.FirstPrice, Is.Null);
                Assert.That(ticker.LastPrice, Is.Null);
                Assert.That(ticker.HighPrice, Is.Null);
                Assert.That(ticker.LowPrice, Is.Null);
                Assert.That(ticker.PriceChange, Is.Null);
                Assert.That(ticker.PriceChangePercent, Is.Null);
                Assert.That(ticker.TradeCount, Is.Zero);
                Assert.That(ticker.Volume, Is.Zero);
                Assert.That(ticker.QuoteVolume, Is.Zero);
                return result;
            }, "GetTickersNoTrades");

            await tester.ValidateAsync(async client =>
            {
                var result = await client.ExchangeApi.ExchangeData.GetMarkPricesAsync(SymbolType.Perpetual, "SOL_USDC_PERP");
                Assert.That(result.Success, Is.True, result.Error?.ToString());
                Assert.That(result.Data[0].NextFundingTime, Is.EqualTo(start));
                Assert.That(result.Data[0].FundingRate, Is.EqualTo(-0.0000125m));
                return result;
            }, "GetMarkPrices");
            await tester.ValidateAsync(async client =>
            {
                var result = await client.ExchangeApi.ExchangeData.GetMarkPricesAsync();
                Assert.That(result.Success, Is.True, result.Error?.ToString());
                Assert.That(new Uri(result.RequestUrl!).Query, Is.Empty);
                Assert.That(result.Data[0].FundingRate, Is.Null);
                Assert.That(result.Data[0].IndexPrice, Is.Null);
                Assert.That(result.Data[0].NextFundingTime, Is.Null);
                return result;
            }, "GetMarkPricesWithoutFunding");
            await tester.ValidateAsync(client => client.ExchangeApi.ExchangeData.GetOpenInterestAsync(symbol: "SOL_USDC_PERP"), "GetOpenInterest");
            await tester.ValidateAsync(async client =>
            {
                var result = await client.ExchangeApi.ExchangeData.GetOpenInterestAsync([SymbolType.Spot, SymbolType.Perpetual]);
                Assert.That(result.Success, Is.True, result.Error?.ToString());
                Assert.That(new Uri(result.RequestUrl!).Query.TrimStart('?').Split('&'),
                    Is.EquivalentTo(new[] { "marketType=SPOT", "marketType=PERP" }));
                Assert.That(result.Data[0].Timestamp, Is.EqualTo(start.AddMilliseconds(18)));
                Assert.That(result.Data[1].OpenInterest, Is.Null);
                return result;
            }, "GetOpenInterestByType");
            await tester.ValidateAsync(async client =>
            {
                var result = await client.ExchangeApi.ExchangeData.GetFundingRatesAsync("SOL_USDC_PERP", limit: 1, offset: 2);
                Assert.That(result.Success, Is.True, result.Error?.ToString());
                Assert.That(result.Data[0].IntervalEndTime, Is.EqualTo(start));
                return result;
            }, "GetFundingRates");
        }

        [TestCase(400, "{\"code\":\"INVALID_CLIENT_REQUEST\",\"message\":\"Symbol not found\"}", "INVALID_CLIENT_REQUEST", "Symbol not found")]
        public async Task ValidatePublicErrorResponse(int status, string body, string code, string message)
        {
            var handler = new BackpackRestMessageHandler(BackpackErrors.Errors);
            using var response = new HttpResponseMessage();
            using var stream = new MemoryStream(Encoding.UTF8.GetBytes(body));
            var error = await handler.ParseErrorResponse(status, response.Headers, stream);
            Assert.That(error.ErrorCode, Is.EqualTo(code));
            Assert.That(error.Message, Is.EqualTo(message));
        }

        private bool IsAuthenticated(IHttpResult result)
            => IsAuthenticated(result, "5000");

        private static bool IsAuthenticated(IHttpResult result, string window)
        {
            var headers = result.RequestHeaders!;
            if (!headers.Contains("X-Signature"))
                return false;

            Assert.That(headers.GetValues("X-API-Key"), Is.EqualTo(new[] { TestKey }));
            Assert.That(headers.GetValues("X-Window"), Is.EqualTo(new[] { window }));
            Assert.That(headers.Contains("X-Timestamp"), Is.True);
            return true;
        }
    }
}
