using Backpack.Net.Enums;
using Backpack.Net.Interfaces.Clients.ExchangeApi;
using Backpack.Net.Objects.Models;
using CryptoExchange.Net;
using CryptoExchange.Net.Converters.SystemTextJson;
using CryptoExchange.Net.Objects;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace Backpack.Net.Clients.ExchangeApi
{
    /// <inheritdoc />
    internal class BackpackRestClientExchangeApiTrading : IBackpackRestClientExchangeApiTrading
    {
        private static readonly RequestDefinitionCache _definitions = new RequestDefinitionCache();
        private readonly BackpackRestClientExchangeApi _baseClient;
        private readonly ILogger _logger;

        internal BackpackRestClientExchangeApiTrading(ILogger logger, BackpackRestClientExchangeApi baseClient)
        {
            _baseClient = baseClient;
            _logger = logger;
        }

        #region Get Open Order

        /// <inheritdoc />
        public async Task<HttpResult<BackpackOrder>> GetOpenOrderAsync(string symbol, string? orderId = null, long? clientId = null, CancellationToken ct = default)
        {
            if ((orderId == null) == (clientId == null))
                return HttpResult.Fail<BackpackOrder>(BackpackExchange.Metadata.Id, ArgumentError.Invalid(nameof(orderId), "Specify exactly one of orderId and clientId"));

            var parameters = new Parameters(BackpackExchange._parameterSerializationSettings);
            parameters.Add("symbol", symbol);
            parameters.Add("orderId", orderId);
            parameters.Add("clientId", clientId);
            var request = _definitions.GetOrCreate(HttpMethod.Get, _baseClient.BaseAddress, "/api/v1/order", BackpackExchange.RateLimiter.Backpack, 1, true);
            return await _baseClient.SendAsync<BackpackOrder>(request, parameters, ct).ConfigureAwait(false);
        }

        #endregion

        #region Place Order

        /// <inheritdoc />
        public async Task<HttpResult<BackpackOrder>> PlaceOrderAsync(
            string symbol,
            OrderSide side,
            OrderType orderType,
            decimal? quantity = null,
            decimal? price = null,
            decimal? quoteQuantity = null,
            long? clientId = null,
            TimeInForce? timeInForce = null,
            bool? postOnly = null,
            bool? reduceOnly = null,
            SelfTradePrevention? selfTradePrevention = null,
            bool? autoBorrow = null,
            bool? autoBorrowRepay = null,
            bool? autoLend = null,
            bool? autoLendRedeem = null,
            TriggerPriceType? triggerBy = null,
            decimal? triggerPrice = null,
            decimal? triggerQuantity = null,
            TriggerPriceType? stopLossTriggerBy = null,
            decimal? stopLossTriggerPrice = null,
            decimal? stopLossLimitPrice = null,
            TriggerPriceType? takeProfitTriggerBy = null,
            decimal? takeProfitTriggerPrice = null,
            decimal? takeProfitLimitPrice = null,
            decimal? slippageTolerance = null,
            SlippageToleranceType? slippageToleranceType = null,
            CancellationToken ct = default)
        {
            var parameters = new Parameters(BackpackExchange._bodyParameterSerializationSettings);
            parameters.Add("symbol", symbol);
            parameters.Add("side", side);
            parameters.Add("orderType", orderType);
            parameters.Add("clientId", clientId);
            parameters.Add("quantity", quantity);
            parameters.Add("quoteQuantity", quoteQuantity);
            parameters.Add("price", price);
            parameters.Add("timeInForce", timeInForce);
            parameters.Add("postOnly", postOnly);
            parameters.Add("reduceOnly", reduceOnly);
            parameters.Add("selfTradePrevention", selfTradePrevention);
            parameters.Add("autoBorrow", autoBorrow);
            parameters.Add("autoBorrowRepay", autoBorrowRepay);
            parameters.Add("autoLend", autoLend);
            parameters.Add("autoLendRedeem", autoLendRedeem);
            parameters.Add("triggerBy", triggerBy);
            parameters.Add("triggerPrice", triggerPrice);
            parameters.Add("triggerQuantity", triggerQuantity);
            parameters.Add("stopLossTriggerBy", stopLossTriggerBy);
            parameters.Add("stopLossTriggerPrice", stopLossTriggerPrice);
            parameters.Add("stopLossLimitPrice", stopLossLimitPrice);
            parameters.Add("takeProfitTriggerBy", takeProfitTriggerBy);
            parameters.Add("takeProfitTriggerPrice", takeProfitTriggerPrice);
            parameters.Add("takeProfitLimitPrice", takeProfitLimitPrice);
            parameters.Add("slippageTolerance", slippageTolerance);
            parameters.Add("slippageToleranceType", slippageToleranceType);

            Dictionary<string, string>? headers = null;
            if (LibraryHelpers.TryGetClientReference(() => _baseClient.ClientOptions.BrokerKey, "Backpack", "Key", out var id))
            {
                headers = new Dictionary<string, string>();
                headers["X-BROKER-KEY"] = id!;
            }
            var request = _definitions.GetOrCreate(HttpMethod.Post, _baseClient.BaseAddress, "/api/v1/order", BackpackExchange.RateLimiter.Backpack, 1, true);
            return await _baseClient.SendAsync<BackpackOrder>(request, parameters, ct, headers: headers).ConfigureAwait(false);
        }

        #endregion

        #region Cancel Order

        /// <inheritdoc />
        public async Task<HttpResult<BackpackOrder?>> CancelOrderAsync(string symbol, string? orderId = null, long? clientId = null, CancellationToken ct = default)
        {
            if ((orderId == null) == (clientId == null))
                return HttpResult.Fail<BackpackOrder?>(BackpackExchange.Metadata.Id, ArgumentError.Invalid(nameof(orderId), "Specify exactly one of orderId and clientId"));

            var parameters = new Parameters(BackpackExchange._bodyParameterSerializationSettings);
            parameters.Add("symbol", symbol);
            parameters.Add("orderId", orderId);
            parameters.Add("clientId", clientId);
            var request = _definitions.GetOrCreate(HttpMethod.Delete, _baseClient.BaseAddress, "/api/v1/order", BackpackExchange.RateLimiter.Backpack, 1, true, allowEmptyResponse: true);
            return await _baseClient.SendAsync<BackpackOrder?>(request, parameters, ct).ConfigureAwait(false);
        }

        #endregion

        #region Place Multiple Orders

        /// <inheritdoc />
        public async Task<HttpResult<CallResult<BackpackOrder>[]>> PlaceMultipleOrdersAsync(IEnumerable<BackpackOrderRequest> orders, CancellationToken ct = default)
        {
            var batch = orders.Take(51).ToArray();
            if (batch.Length is 0 or > 50)
                return HttpResult.Fail<CallResult<BackpackOrder>[]>(BackpackExchange.Metadata.Id, ArgumentError.Invalid(nameof(orders), "Specify 1 to 50 orders"));

            var orderParameters = new Parameters[batch.Length];
            for (var i = 0; i < batch.Length; i++)
            {
                var order = batch[i];
                var item = new Parameters(BackpackExchange._bodyParameterSerializationSettings);
                item.Add("symbol", order.Symbol);
                item.Add("side", order.Side);
                item.Add("orderType", order.OrderType);
                item.Add("clientId", order.ClientId);
                item.Add("quantity", order.Quantity);
                item.Add("quoteQuantity", order.QuoteQuantity);
                item.Add("price", order.Price);
                item.Add("timeInForce", order.TimeInForce);
                item.Add("postOnly", order.PostOnly);
                item.Add("reduceOnly", order.ReduceOnly);
                item.Add("selfTradePrevention", order.SelfTradePrevention);
                item.Add("autoBorrow", order.AutoBorrow);
                item.Add("autoBorrowRepay", order.AutoBorrowRepay);
                item.Add("autoLend", order.AutoLend);
                item.Add("autoLendRedeem", order.AutoLendRedeem);
                item.Add("triggerBy", order.TriggerBy);
                item.Add("triggerPrice", order.TriggerPrice);
                item.Add("triggerQuantity", order.TriggerQuantity);
                item.Add("stopLossTriggerBy", order.StopLossTriggerBy);
                item.Add("stopLossTriggerPrice", order.StopLossTriggerPrice);
                item.Add("stopLossLimitPrice", order.StopLossLimitPrice);
                item.Add("takeProfitTriggerBy", order.TakeProfitTriggerBy);
                item.Add("takeProfitTriggerPrice", order.TakeProfitTriggerPrice);
                item.Add("takeProfitLimitPrice", order.TakeProfitLimitPrice);
                item.Add("slippageTolerance", order.SlippageTolerance);
                item.Add("slippageToleranceType", order.SlippageToleranceType);
                orderParameters[i] = item;
            }

            Dictionary<string, string>? headers = null;
            if (LibraryHelpers.TryGetClientReference(() => _baseClient.ClientOptions.BrokerKey, "Backpack", "Id", out var id))
            {
                headers = new Dictionary<string, string>();
                headers["X-BROKER-ID"] = id!;
            }

            var parameters = new Parameters(orderParameters, BackpackExchange._bodyParameterSerializationSettings);
            var request = _definitions.GetOrCreate(HttpMethod.Post, _baseClient.BaseAddress, "/api/v1/orders", BackpackExchange.RateLimiter.Backpack, 1, true);
            var result = await _baseClient.SendAsync<BackpackBatchOrderResult[]>(request, parameters, ct, headers: headers).ConfigureAwait(false);
            if (!result.Success)
                return HttpResult.Fail<CallResult<BackpackOrder>[]>(result);

            var results = result.Data.Select(item =>
            {
                if (item.Operation == BatchOrderOperation.Success)
                    return CallResult.Ok<BackpackOrder>(item);

                var code = item.Code ?? "UNKNOWN";
                return CallResult.Fail<BackpackOrder>(new ServerError(code, BackpackErrors.Errors.GetErrorInfo(code, item.Message)));
            });
            return HttpResult.Ok(result, results.ToArray());
        }

        #endregion

        #region Get Open Orders

        /// <inheritdoc />
        public async Task<HttpResult<BackpackOrder[]>> GetOpenOrdersAsync(SymbolType? type = null, string? symbol = null, CancellationToken ct = default)
        {
            var parameters = new Parameters(BackpackExchange._parameterSerializationSettings);
            parameters.Add("marketType", type);
            parameters.Add("symbol", symbol);
            var request = _definitions.GetOrCreate(HttpMethod.Get, _baseClient.BaseAddress, "/api/v1/orders", BackpackExchange.RateLimiter.Backpack, 1, true);
            return await _baseClient.SendAsync<BackpackOrder[]>(request, parameters, ct).ConfigureAwait(false);
        }

        #endregion

        #region Cancel All Orders

        /// <inheritdoc />
        public async Task<HttpResult<BackpackOrder[]?>> CancelAllOrdersAsync(string? symbol = null, CancelOrderType? orderType = null, CancellationToken ct = default)
        {
            var parameters = new Parameters(BackpackExchange._bodyParameterSerializationSettings);
            parameters.Add("symbol", symbol);
            parameters.Add("orderType", orderType);
            var request = _definitions.GetOrCreate(HttpMethod.Delete, _baseClient.BaseAddress, "/api/v1/orders", BackpackExchange.RateLimiter.Backpack, 1, true, allowEmptyResponse: true);
            return await _baseClient.SendAsync<BackpackOrder[]?>(request, parameters, ct).ConfigureAwait(false);
        }

        #endregion

        #region Get User Trades

        /// <inheritdoc />
        public async Task<HttpResult<BackpackUserTrade[]>> GetUserTradesAsync(
            SymbolType? type = null,
            string? symbol = null,
            string? orderId = null,
            string? strategyId = null,
            TradeType? tradeType = null,
            AssetClass? assetClass = null,
            SortDirection? sortDirection = null,
            DateTime? startTime = null,
            DateTime? endTime = null,
            int? limit = null,
            long? offset = null,
            CancellationToken ct = default)
        {
            var parameters = new Parameters(BackpackExchange._parameterSerializationSettings);
            parameters.Add("marketType", type);
            parameters.Add("symbol", symbol);
            parameters.Add("orderId", orderId);
            parameters.Add("strategyId", strategyId);
            parameters.Add("fillType", tradeType);
            parameters.Add("assetClass", assetClass);
            parameters.Add("sortDirection", sortDirection);
            parameters.Add("from", startTime);
            parameters.Add("to", endTime);
            parameters.Add("limit", limit);
            parameters.Add("offset", offset);
            var request = _definitions.GetOrCreate(HttpMethod.Get, _baseClient.BaseAddress, "/wapi/v1/history/fills", BackpackExchange.RateLimiter.Backpack, 1, true);
            return await _baseClient.SendAsync<BackpackUserTrade[]>(request, parameters, ct).ConfigureAwait(false);
        }

        #endregion

        #region Get Order History

        /// <inheritdoc />
        public async Task<HttpResult<BackpackOrder[]>> GetOrderHistoryAsync(
            SymbolType? type = null,
            string? symbol = null,
            string? orderId = null,
            string? strategyId = null,
            AssetClass? assetClass = null,
            SortDirection? sortDirection = null,
            int? limit = null,
            long? offset = null,
            CancellationToken ct = default)
        {
            var parameters = new Parameters(BackpackExchange._parameterSerializationSettings);
            parameters.Add("marketType", type);
            parameters.Add("symbol", symbol);
            parameters.Add("orderId", orderId);
            parameters.Add("strategyId", strategyId);
            parameters.Add("assetClass", assetClass);
            parameters.Add("sortDirection", sortDirection);
            parameters.Add("limit", limit);
            parameters.Add("offset", offset);
            var request = _definitions.GetOrCreate(HttpMethod.Get, _baseClient.BaseAddress, "/wapi/v1/history/orders", BackpackExchange.RateLimiter.Backpack, 1, true);
            return await _baseClient.SendAsync<BackpackOrder[]>(request, parameters, ct).ConfigureAwait(false);
        }

        #endregion

        #region Get Open Positions

        /// <inheritdoc />
        public async Task<HttpResult<BackpackPosition[]>> GetOpenPositionsAsync(SymbolType? type = null, string? symbol = null, CancellationToken ct = default)
        {
            var parameters = new Parameters(BackpackExchange._parameterSerializationSettings);
            parameters.Add("marketType", type);
            parameters.Add("symbol", symbol);
            var request = _definitions.GetOrCreate(HttpMethod.Get, _baseClient.BaseAddress, "/api/v1/position", BackpackExchange.RateLimiter.Backpack, 1, true);
            return await _baseClient.SendAsync<BackpackPosition[]>(request, parameters, ct).ConfigureAwait(false);
        }

        #endregion

        #region Get Position History

        /// <inheritdoc />
        public async Task<HttpResult<BackpackPositionHistory[]>> GetPositionHistoryAsync(
            IEnumerable<SymbolType>? types = null,
            string? symbol = null,
            PositionState? state = null,
            SortDirection? sortDirection = null,
            int? limit = null,
            long? offset = null,
            CancellationToken ct = default)
        {
            var parameters = new Parameters(BackpackExchange._parameterSerializationSettings);
            parameters.AddArray("marketType", types?.Select(type => EnumConverter.GetString(type)));
            parameters.Add("symbol", symbol);
            parameters.Add("state", state);
            parameters.Add("sortDirection", sortDirection);
            parameters.Add("limit", limit);
            parameters.Add("offset", offset);
            var request = _definitions.GetOrCreate(HttpMethod.Get, _baseClient.BaseAddress, "/wapi/v1/history/position", BackpackExchange.RateLimiter.Backpack, 1, true);
            return await _baseClient.SendAsync<BackpackPositionHistory[]>(request, parameters, ct).ConfigureAwait(false);
        }

        #endregion
    }
}
