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

        #region Get Server Time

        /// <inheritdoc />
        public async Task<HttpResult<DateTime>> GetServerTimeAsync(CancellationToken ct = default)
        {
            var request = _definitions.GetOrCreate(HttpMethod.Get, _baseClient.BaseAddress, "XXX", BackpackExchange.RateLimiter.Backpack, 1, false);
            var result = await _baseClient.SendAsync<BackpackModel>(request, null, ct).ConfigureAwait(false);
            if (!result.Success)
                return HttpResult.Fail<DateTime>(result);

            throw new NotImplementedException();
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
            parameters.Add("fill", fill, BoolSerialization.String);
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
            var request = _definitions.GetOrCreate(HttpMethod.Get, _baseClient.BaseAddress, "/api/v1/ticker", BackpackExchange.RateLimiter.Backpack, 1, false);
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
            var request = _definitions.GetOrCreate(HttpMethod.Get, _baseClient.BaseAddress, "/api/v1/tickers", BackpackExchange.RateLimiter.Backpack, 1, false, arraySerialization: ArrayParametersSerialization.MultipleValues);
            return await _baseClient.SendAsync<BackpackTicker[]>(request, parameters, ct).ConfigureAwait(false);
        }

        #endregion
    }
}
