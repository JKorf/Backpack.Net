using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using CryptoExchange.Net.Converters.SystemTextJson;
using CryptoExchange.Net.Objects;
using Microsoft.Extensions.Logging;
using Backpack.Net.Interfaces.Clients.ExchangeApi;
using Backpack.Net.Objects.Models;
using Backpack.Net.Enums;
using CryptoExchange.Net.Objects.Errors;

namespace Backpack.Net.Clients.ExchangeApi
{
    /// <inheritdoc />
    internal class BackpackRestClientExchangeApiExchangeData : IBackpackRestClientExchangeApiExchangeData
    {
        private readonly BackpackRestClientExchangeApi _baseClient;
        private static readonly RequestDefinitionCache _definitions = new RequestDefinitionCache();

        internal BackpackRestClientExchangeApiExchangeData(ILogger logger, BackpackRestClientExchangeApi baseClient)
        {
            _baseClient = baseClient;
        }

        #region Get Assets

        /// <inheritdoc />
        public async Task<HttpResult<BackpackAsset[]>> GetAssetsAsync(string? country = null, CancellationToken ct = default)
        {
            var parameters = new Parameters(BackpackExchange._parameterSerializationSettings);
            parameters.Add("country", country);
            var request = _definitions.GetOrCreate(HttpMethod.Get, _baseClient.BaseAddress, "/api/v1/assets", BackpackExchange.RateLimiter.Backpack, 1, false);
            return await _baseClient.SendAsync<BackpackAsset[]>(request, parameters, ct).ConfigureAwait(false);
        }

        #endregion

        #region Get Collateral

        /// <inheritdoc />
        public async Task<HttpResult<BackpackCollateral[]>> GetCollateralAsync(CancellationToken ct = default)
        {
            var request = _definitions.GetOrCreate(HttpMethod.Get, _baseClient.BaseAddress, "/api/v1/collateral", BackpackExchange.RateLimiter.Backpack, 1, false);
            return await _baseClient.SendAsync<BackpackCollateral[]>(request, null, ct).ConfigureAwait(false);
        }

        #endregion

        #region Get Borrow Lend Symbols

        /// <inheritdoc />
        public async Task<HttpResult<BackpackBorrowLendSymbol[]>> GetBorrowLendSymbolsAsync(CancellationToken ct = default)
        {
            var request = _definitions.GetOrCreate(HttpMethod.Get, _baseClient.BaseAddress, "/api/v1/borrowLend/markets", BackpackExchange.RateLimiter.Backpack, 1, false);
            return await _baseClient.SendAsync<BackpackBorrowLendSymbol[]>(request, null, ct).ConfigureAwait(false);
        }

        #endregion

        #region Get Borrow Lend History

        /// <inheritdoc />
        public async Task<HttpResult<BackpackBorrowLendHistory[]>> GetBorrowLendHistoryAsync(BorrowLendInterval interval, string? asset = null, CancellationToken ct = default)
        {
            var parameters = new Parameters(BackpackExchange._parameterSerializationSettings);
            parameters.Add("interval", interval);
            parameters.Add("symbol", asset);
            var request = _definitions.GetOrCreate(HttpMethod.Get, _baseClient.BaseAddress, "/api/v1/borrowLend/markets/history", BackpackExchange.RateLimiter.Backpack, 1, false);
            return await _baseClient.SendAsync<BackpackBorrowLendHistory[]>(request, parameters, ct).ConfigureAwait(false);
        }

        #endregion

        #region Get Apy Rates

        /// <inheritdoc />
        public async Task<HttpResult<BackpackApyRates>> GetApyRatesAsync(int? tierId = null, CancellationToken ct = default)
        {
            var parameters = new Parameters(BackpackExchange._parameterSerializationSettings);
            parameters.Add("tierId", tierId);
            var request = _definitions.GetOrCreate(HttpMethod.Get, _baseClient.BaseAddress, "/api/v1/borrowLend/apy", BackpackExchange.RateLimiter.Backpack, 1, false);
            return await _baseClient.SendAsync<BackpackApyRates>(request, parameters, ct).ConfigureAwait(false);
        }

        #endregion

        #region Get Stock Sessions

        /// <inheritdoc />
        public async Task<HttpResult<BackpackStockSession[]>> GetStockSessionsAsync(CancellationToken ct = default)
        {
            var request = _definitions.GetOrCreate(HttpMethod.Get, _baseClient.BaseAddress, "/api/v1/stockSessions", BackpackExchange.RateLimiter.Backpack, 1, false);
            return await _baseClient.SendAsync<BackpackStockSession[]>(request, null, ct).ConfigureAwait(false);
        }

        #endregion

        #region Get Stock Holidays

        /// <inheritdoc />
        public async Task<HttpResult<BackpackStockHoliday[]>> GetStockHolidaysAsync(CancellationToken ct = default)
        {
            var request = _definitions.GetOrCreate(HttpMethod.Get, _baseClient.BaseAddress, "/api/v1/stockHolidays", BackpackExchange.RateLimiter.Backpack, 1, false);
            return await _baseClient.SendAsync<BackpackStockHoliday[]>(request, null, ct).ConfigureAwait(false);
        }

        #endregion

        #region Get Securities

        /// <inheritdoc />
        public async Task<HttpResult<BackpackSecurity[]>> GetSecuritiesAsync(CancellationToken ct = default)
        {
            var request = _definitions.GetOrCreate(HttpMethod.Get, _baseClient.BaseAddress, "/api/v1/securities", BackpackExchange.RateLimiter.Backpack, 1, false);
            return await _baseClient.SendAsync<BackpackSecurity[]>(request, null, ct).ConfigureAwait(false);
        }

        #endregion

        #region Get Stock Indicative Quote

        /// <inheritdoc />
        public async Task<HttpResult<BackpackStockIndicativeQuote>> GetStockIndicativeQuoteAsync(string symbol, OrderSide side, decimal quantity, CancellationToken ct = default)
        {
            var parameters = new Parameters(BackpackExchange._parameterSerializationSettings);
            parameters.Add("symbol", symbol);
            parameters.Add("side", side);
            parameters.Add("quantity", quantity);
            var request = _definitions.GetOrCreate(HttpMethod.Get, _baseClient.BaseAddress, "/api/v1/stockIndicativeQuote", BackpackExchange.RateLimiter.Backpack, 1, false);
            return await _baseClient.SendAsync<BackpackStockIndicativeQuote>(request, parameters, ct).ConfigureAwait(false);
        }

        #endregion

        #region Get Stock Corporate Actions

        /// <inheritdoc />
        public async Task<HttpResult<BackpackStockCorporateAction[]>> GetStockCorporateActionsAsync(string? symbol = null, CancellationToken ct = default)
        {
            var parameters = new Parameters(BackpackExchange._parameterSerializationSettings);
            parameters.Add("symbol", symbol);
            var request = _definitions.GetOrCreate(HttpMethod.Get, _baseClient.BaseAddress, "/api/v1/stocks/corporateActions", BackpackExchange.RateLimiter.Backpack, 1, false);
            return await _baseClient.SendAsync<BackpackStockCorporateAction[]>(request, parameters, ct).ConfigureAwait(false);
        }

        #endregion

        #region Get System Status

        /// <inheritdoc />
        public async Task<HttpResult<BackpackSystemStatus>> GetSystemStatusAsync(CancellationToken ct = default)
        {
            var request = _definitions.GetOrCreate(HttpMethod.Get, _baseClient.BaseAddress, "/api/v1/status", BackpackExchange.RateLimiter.Backpack, 1, false);
            return await _baseClient.SendAsync<BackpackSystemStatus>(request, null, ct).ConfigureAwait(false);
        }

        #endregion

        #region Ping

        /// <inheritdoc />
        public async Task<HttpResult> PingAsync(CancellationToken ct = default)
        {
            var request = _definitions.GetOrCreate(HttpMethod.Get, _baseClient.BaseAddress, "/api/v1/ping", BackpackExchange.RateLimiter.Backpack, 1, false);
            return await _baseClient.SendAsync(request, null, ct).ConfigureAwait(false);
        }

        #endregion

        #region Get Server Time

        /// <inheritdoc />
        public async Task<HttpResult<DateTime>> GetServerTimeAsync(CancellationToken ct = default)
        {
            var request = _definitions.GetOrCreate(HttpMethod.Get, _baseClient.BaseAddress, "/api/v1/time", BackpackExchange.RateLimiter.Backpack, 1, false);
            return await _baseClient.SendAsync<DateTime>(request, null, ct).ConfigureAwait(false);
        }

        #endregion

        #region Get Wallets

        /// <inheritdoc />
        public async Task<HttpResult<BackpackWallet[]>> GetWalletsAsync(CancellationToken ct = default)
        {
            var request = _definitions.GetOrCreate(HttpMethod.Get, _baseClient.BaseAddress, "/api/v1/wallets", BackpackExchange.RateLimiter.Backpack, 1, false);
            return await _baseClient.SendAsync<BackpackWallet[]>(request, null, ct).ConfigureAwait(false);
        }

        #endregion

        #region Get Recent Trades

        /// <inheritdoc />
        public async Task<HttpResult<BackpackTrade[]>> GetRecentTradesAsync(string symbol, int? limit = null, CancellationToken ct = default)
        {
            var parameters = new Parameters(BackpackExchange._parameterSerializationSettings);
            parameters.Add("symbol", symbol);
            parameters.Add("limit", limit);
            var request = _definitions.GetOrCreate(HttpMethod.Get, _baseClient.BaseAddress, "/api/v1/trades", BackpackExchange.RateLimiter.Backpack, 1, false);
            return await _baseClient.SendAsync<BackpackTrade[]>(request, parameters, ct).ConfigureAwait(false);
        }

        #endregion

        #region Get Historical Trades

        /// <inheritdoc />
        public async Task<HttpResult<BackpackTrade[]>> GetHistoricalTradesAsync(string symbol, int? limit = null, int? offset = null, CancellationToken ct = default)
        {
            var parameters = new Parameters(BackpackExchange._parameterSerializationSettings);
            parameters.Add("symbol", symbol);
            parameters.Add("limit", limit);
            parameters.Add("offset", offset);
            var request = _definitions.GetOrCreate(HttpMethod.Get, _baseClient.BaseAddress, "/api/v1/trades/history", BackpackExchange.RateLimiter.Backpack, 1, false);
            return await _baseClient.SendAsync<BackpackTrade[]>(request, parameters, ct).ConfigureAwait(false);
        }

        #endregion

        #region Get Symbols

        /// <inheritdoc />
        public async Task<HttpResult<BackpackSymbol[]>> GetSymbolsAsync(SymbolType? type = null, CancellationToken ct = default)
        {
            var parameters = new Parameters(BackpackExchange._parameterSerializationSettings);
            parameters.Add("marketType", type);
            var request = _definitions.GetOrCreate(HttpMethod.Get, _baseClient.BaseAddress, "/api/v1/markets", BackpackExchange.RateLimiter.Backpack, 1, false);
            var result = await _baseClient.SendAsync<BackpackSymbol[]>(request, parameters, ct).ConfigureAwait(false);
            return result;
        }

        #endregion

        #region Get Symbol

        /// <inheritdoc />
        public async Task<HttpResult<BackpackSymbol>> GetSymbolAsync(string symbol, CancellationToken ct = default)
        {
            var parameters = new Parameters(BackpackExchange._parameterSerializationSettings);
            parameters.Add("symbol", symbol);
            var request = _definitions.GetOrCreate(HttpMethod.Get, _baseClient.BaseAddress, "/api/v1/market", BackpackExchange.RateLimiter.Backpack, 1, false);
            return await _baseClient.SendAsync<BackpackSymbol>(request, parameters, ct).ConfigureAwait(false);
        }

        #endregion

        #region Get Order Book

        /// <inheritdoc />
        public async Task<HttpResult<BackpackOrderBook>> GetOrderBookAsync(string symbol, int? limit = null, CancellationToken ct = default)
        {
            var parameters = new Parameters(BackpackExchange._parameterSerializationSettings);
            parameters.Add("symbol", symbol);
            parameters.Add("limit", limit);
            var request = _definitions.GetOrCreate(HttpMethod.Get, _baseClient.BaseAddress, "/api/v1/depth", BackpackExchange.RateLimiter.Backpack, 1, false);
            return await _baseClient.SendAsync<BackpackOrderBook>(request, parameters, ct).ConfigureAwait(false);
        }

        #endregion

        #region Get Klines

        /// <inheritdoc />
        public async Task<HttpResult<BackpackKline[]>> GetKlinesAsync(string symbol, KlineInterval interval, DateTime startTime, KlinePriceType? priceType = null, MarketDataSource? source = null, bool? fill = null, DateTime? endTime = null, CancellationToken ct = default)
        {
            var parameters = new Parameters(BackpackExchange._parameterSerializationSettings);
            parameters.Add("symbol", symbol);
            parameters.Add("interval", interval);
            parameters.Add("startTime", startTime, DateTimeSerialization.SecondsNumber);
            parameters.Add("priceType", priceType);
            parameters.Add("source", source);
            parameters.Add("fill", fill);
            parameters.Add("endTime", endTime, DateTimeSerialization.SecondsNumber);
            var request = _definitions.GetOrCreate(HttpMethod.Get, _baseClient.BaseAddress, "/api/v1/klines", BackpackExchange.RateLimiter.Backpack, 1, false);
            return await _baseClient.SendAsync<BackpackKline[]>(request, parameters, ct).ConfigureAwait(false);
        }

        #endregion

        #region Get Ticker

        /// <inheritdoc />
        public async Task<HttpResult<BackpackTicker>> GetTickerAsync(string symbol, TickerInterval? interval = null, MarketDataSource? source = null, CancellationToken ct = default)
        {
            var parameters = new Parameters(BackpackExchange._parameterSerializationSettings);
            parameters.Add("symbol", symbol);
            parameters.Add("interval", interval);
            parameters.Add("source", source);
            var request = _definitions.GetOrCreate(HttpMethod.Get, _baseClient.BaseAddress, "/api/v1/ticker", BackpackExchange.RateLimiter.Backpack, 1, false,
                allowEmptyResponse: true);
            return await _baseClient.SendAsync<BackpackTicker>(request, parameters, ct).ConfigureAwait(false);
        }

        #endregion

        #region Get Tickers

        /// <inheritdoc />
        public async Task<HttpResult<BackpackTicker[]>> GetTickersAsync(IEnumerable<SymbolType>? types = null, TickerInterval? interval = null, MarketDataSource? source = null, CancellationToken ct = default)
        {
            var parameters = new Parameters(BackpackExchange._parameterSerializationSettings);
            parameters.AddArray("marketType", types?.Select(type => EnumConverter.GetString(type)));
            parameters.Add("interval", interval);
            parameters.Add("source", source);
            var request = _definitions.GetOrCreate(HttpMethod.Get, _baseClient.BaseAddress, "/api/v1/tickers", BackpackExchange.RateLimiter.Backpack, 1, false);
            return await _baseClient.SendAsync<BackpackTicker[]>(request, parameters, ct).ConfigureAwait(false);
        }

        #endregion

        #region Get Mark Prices

        /// <inheritdoc />
        public async Task<HttpResult<BackpackMarkPrice[]>> GetMarkPricesAsync(SymbolType? type = null, string? symbol = null, CancellationToken ct = default)
        {
            var parameters = new Parameters(BackpackExchange._parameterSerializationSettings);
            parameters.Add("marketType", type);
            parameters.Add("symbol", symbol);
            var request = _definitions.GetOrCreate(HttpMethod.Get, _baseClient.BaseAddress, "/api/v1/markPrices", BackpackExchange.RateLimiter.Backpack, 1, false);
            return await _baseClient.SendAsync<BackpackMarkPrice[]>(request, parameters, ct).ConfigureAwait(false);
        }

        #endregion

        #region Get Open Interest

        /// <inheritdoc />
        public async Task<HttpResult<BackpackOpenInterest[]>> GetOpenInterestAsync(IEnumerable<SymbolType>? types = null, string? symbol = null, CancellationToken ct = default)
        {
            var parameters = new Parameters(BackpackExchange._parameterSerializationSettings);
            parameters.AddArray("marketType", types?.Select(type => EnumConverter.GetString(type)));
            parameters.Add("symbol", symbol);
            var request = _definitions.GetOrCreate(HttpMethod.Get, _baseClient.BaseAddress, "/api/v1/openInterest", BackpackExchange.RateLimiter.Backpack, 1, false);
            return await _baseClient.SendAsync<BackpackOpenInterest[]>(request, parameters, ct).ConfigureAwait(false);
        }

        #endregion

        #region Get Funding Rates

        /// <inheritdoc />
        public async Task<HttpResult<BackpackFundingRate[]>> GetFundingRatesAsync(string symbol, int? limit = null, long? offset = null, CancellationToken ct = default)
        {
            var parameters = new Parameters(BackpackExchange._parameterSerializationSettings);
            parameters.Add("symbol", symbol);
            parameters.Add("limit", limit);
            parameters.Add("offset", offset);
            var request = _definitions.GetOrCreate(HttpMethod.Get, _baseClient.BaseAddress, "/api/v1/fundingRates", BackpackExchange.RateLimiter.Backpack, 1, false);
            return await _baseClient.SendAsync<BackpackFundingRate[]>(request, parameters, ct).ConfigureAwait(false);
        }

        #endregion
    }
}
