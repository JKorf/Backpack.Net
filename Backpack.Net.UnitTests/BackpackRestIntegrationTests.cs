using CryptoExchange.Net.Testing;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Backpack.Net.Clients;
using Backpack.Net.Objects.Options;
using System.Threading;
using CryptoExchange.Net.Objects.Errors;

namespace Backpack.Net.UnitTests
{
    [NonParallelizable]
    public class BackpackRestIntegrationTests : RestIntegrationTest<BackpackRestClient>
    {
        public override bool Run { get; set; } = false;

        public override BackpackRestClient GetClient(ILoggerFactory loggerFactory)
        {
            var key = Environment.GetEnvironmentVariable("APIKEY");
            var sec = Environment.GetEnvironmentVariable("APISECRET");

            Authenticated = key != null && sec != null;
            return new BackpackRestClient(null, loggerFactory, Options.Create(new BackpackRestOptions
            {
                AutoTimestamp = false,
                OutputOriginalData = true,
                ApiCredentials = Authenticated ? new BackpackCredentials(key, sec) : null
            }));
        }

        [Test]
        public async Task TestErrorResponseParsing()
        {
            if (!ShouldRun())
                return;

            var result = await CreateClient().ExchangeApi.ExchangeData.GetOrderBookAsync("TST_USDC", default);

            Assert.That(result.Success, Is.False);
            Assert.That(result.Error.ErrorType, Is.EqualTo(ErrorType.InvalidParameter));
        }

        [Test]
        public async Task TestAccount()
        {
            var warnings = new List<Exception>();
            await RunAndCheckResult(client => client.ExchangeApi.Account.GetAccountAsync(CancellationToken.None), true);
            await RunAndCheckResult(client => client.ExchangeApi.Account.GetMaxBorrowQuantityAsync("ETH", CancellationToken.None), true);
            await RunAndCheckResult(client => client.ExchangeApi.Account.GetMaxOrderQuantityAsync("ETH_USDC", Enums.OrderSide.Buy, 1000m, default, default, default, default, CancellationToken.None), true);
            await RunAndCheckResult(client => client.ExchangeApi.Account.GetMaxWithdrawalQuantityAsync("ETH", default, default, CancellationToken.None), true);
            await RunAndCheckResult(client => client.ExchangeApi.Account.GetBalancesAsync(CancellationToken.None), true);
            await RunAndCheckResult(client => client.ExchangeApi.Account.GetCollateralAsync(CancellationToken.None), true);
            await RunAndCheckResult(client => client.ExchangeApi.Account.GetDepositsAsync(default, default, default, default, default, default, CancellationToken.None), true);
            await RunAndCheckResult(client => client.ExchangeApi.Account.GetDepositAddressAsync("Ethereum", CancellationToken.None), true);
            await RunAndCheckResult(client => client.ExchangeApi.Account.GetWithdrawalsAsync(default, default, default, default, default, default, CancellationToken.None), true);
            await RunAndCheckResult(client => client.ExchangeApi.Account.GetDustConversionHistoryAsync(default, default, default, default, default, CancellationToken.None), true);
            await RunAndCheckResult(client => client.ExchangeApi.Account.GetSettlementHistoryAsync(default, default, default, default, default, default, CancellationToken.None), true);
            await RunAndCheckResult(client => client.ExchangeApi.Account.GetFundingPaymentsAsync(default, default, default, default, CancellationToken.None), true);
            await RunAndCheckResult(client => client.ExchangeApi.Account.GetBorrowLendPositionsAsync(CancellationToken.None), true);
            await RunAndCheckResult(client => client.ExchangeApi.Account.GetBorrowHistoryAsync(default, default, default, default, default, default, default, default, default, CancellationToken.None), true);
            await RunAndCheckResult(client => client.ExchangeApi.Account.GetInterestHistoryAsync(default, default, default, default, default, default, default, CancellationToken.None), true);
            await RunAndCheckResult(client => client.ExchangeApi.Account.GetBorrowPositionHistoryAsync(default, default, default, default, default, default, CancellationToken.None), true);

            foreach (var warning in warnings)
                Assert.Warn(warning.Message);
        }

        [Test]
        public async Task TestExchangeData()
        {
            var warnings = new List<Exception>();
            await RunAndCheckResult(client => client.ExchangeApi.ExchangeData.GetSymbolsAsync(default, CancellationToken.None), false);
            await RunAndCheckResult(client => client.ExchangeApi.ExchangeData.GetAssetsAsync(default, CancellationToken.None), false);
            await RunAndCheckResult(client => client.ExchangeApi.ExchangeData.GetCollateralAsync(CancellationToken.None), false);
            await RunAndCheckResult(client => client.ExchangeApi.ExchangeData.GetBorrowLendSymbolsAsync(CancellationToken.None), false);
            await RunAndCheckResult(client => client.ExchangeApi.ExchangeData.GetBorrowLendHistoryAsync(Enums.BorrowLendInterval.OneDay, default, CancellationToken.None), false);
            await RunAndCheckResult(client => client.ExchangeApi.ExchangeData.GetApyRatesAsync(default, CancellationToken.None), false);
            await RunAndCheckResult(client => client.ExchangeApi.ExchangeData.GetStockSessionsAsync(CancellationToken.None), false);
            await RunAndCheckResult(client => client.ExchangeApi.ExchangeData.GetStockHolidaysAsync(CancellationToken.None), false);
            await RunAndCheckResult(client => client.ExchangeApi.ExchangeData.GetSecuritiesAsync(CancellationToken.None), false);
            await RunAndCheckResult(client => client.ExchangeApi.ExchangeData.GetStockIndicativeQuoteAsync("AAPL", Enums.OrderSide.Buy, 1, CancellationToken.None), false);
            await RunAndCheckResult(client => client.ExchangeApi.ExchangeData.GetStockCorporateActionsAsync(default, CancellationToken.None), false);
            await RunAndCheckResult(client => client.ExchangeApi.ExchangeData.GetSystemStatusAsync(CancellationToken.None), false);
            await RunAndCheckResult(client => client.ExchangeApi.ExchangeData.GetWalletsAsync(CancellationToken.None), false);
            await RunAndCheckResult(client => client.ExchangeApi.ExchangeData.GetRecentTradesAsync("ETH_USDC", default, CancellationToken.None), false);
            await RunAndCheckResult(client => client.ExchangeApi.ExchangeData.GetHistoricalTradesAsync("ETH_USDC", default, default, CancellationToken.None), false);
            await RunAndCheckResult(client => client.ExchangeApi.ExchangeData.GetOrderBookAsync("ETH_USDC", default, CancellationToken.None), false);
            await RunAndCheckResult(client => client.ExchangeApi.ExchangeData.GetKlinesAsync("ETH_USDC", Enums.KlineInterval.OneHour, DateTime.UtcNow.AddHours(-10), default, default, default, default, CancellationToken.None), false);
            await RunAndCheckResult(client => client.ExchangeApi.ExchangeData.GetTickerAsync("ETH_USDC", default, default, CancellationToken.None), false);
            await RunAndCheckResult(client => client.ExchangeApi.ExchangeData.GetTickersAsync(default, default, default, CancellationToken.None), false);
            await RunAndCheckResult(client => client.ExchangeApi.ExchangeData.GetMarkPricesAsync(default, default, CancellationToken.None), false);
            await RunAndCheckResult(client => client.ExchangeApi.ExchangeData.GetOpenInterestAsync(default, default, CancellationToken.None), false);
            await RunAndCheckResult(client => client.ExchangeApi.ExchangeData.GetFundingRatesAsync("ETH_USDC_PERP", default, default, CancellationToken.None), false);
            foreach (var warning in warnings)
                Assert.Warn(warning.Message);
        }

        [Test]
        public async Task TestTrading()
        {
            var warnings = new List<Exception>();
            await RunAndCheckResult(client => client.ExchangeApi.Trading.GetOpenOrdersAsync(default, default, CancellationToken.None), true);
            await RunAndCheckResult(client => client.ExchangeApi.Trading.GetUserTradesAsync(default, default, default, default, default, default, default, default, default, default, default, CancellationToken.None), true);
            await RunAndCheckResult(client => client.ExchangeApi.Trading.GetOrderHistoryAsync(default, default, default, default, default, default, default, default, CancellationToken.None), true);
            await RunAndCheckResult(client => client.ExchangeApi.Trading.GetOpenPositionsAsync(default, default, CancellationToken.None), true);
            await RunAndCheckResult(client => client.ExchangeApi.Trading.GetPositionHistoryAsync(default, default, default, default, default, default, CancellationToken.None), true);

            foreach (var warning in warnings)
                Assert.Warn(warning.Message);
        }
    }
}
