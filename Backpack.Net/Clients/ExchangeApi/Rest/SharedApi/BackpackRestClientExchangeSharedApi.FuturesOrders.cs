using Backpack.Net.Enums;
using Backpack.Net.Objects.Models;
using CryptoExchange.Net;
using CryptoExchange.Net.Objects;
using CryptoExchange.Net.SharedApis;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Backpack.Net.Clients.ExchangeApi
{
    internal partial class BackpackRestClientExchangeSharedApi
    {
        #region Get Futures Order

        public GetFuturesOrderOptions GetFuturesOrderOptions { get; } = new GetFuturesOrderOptions(_exchangeName, true);

        async Task<IExchangeCallResult<SharedFuturesOrder>> IGetFuturesOrder.GetFuturesOrderAsync(GetOrderRequest request, CancellationToken ct)
            => await GetFuturesOrderAsync(request, ct).ConfigureAwait(false);

        public async Task<HttpResult<SharedFuturesOrder>> GetFuturesOrderAsync(GetOrderRequest request, CancellationToken ct = default)
        {
            var error = GetFuturesOrderOptions.ValidateRequest(request, this);
            if (error != null)
                return HttpResult.Fail<SharedFuturesOrder>(Exchange, error);

            var result = await FindOrderAsync(request, SymbolType.Perpetual, false, ct).ConfigureAwait(false);
            return result.Success ? HttpResult.Ok(result, MapFuturesOrder(result.Data, request.Symbol)) : HttpResult.Fail<SharedFuturesOrder>(result);
        }

        #endregion

        #region Cancel Futures Order

        public CancelFuturesOrderOptions CancelFuturesOrderOptions { get; } = new CancelFuturesOrderOptions(_exchangeName, true);

        async Task<IExchangeCallResult<SharedId>> ICancelFuturesOrder.CancelFuturesOrderAsync(CancelOrderRequest request, CancellationToken ct)
            => await CancelFuturesOrderAsync(request, ct).ConfigureAwait(false);

        public async Task<HttpResult<SharedId>> CancelFuturesOrderAsync(CancelOrderRequest request, CancellationToken ct = default)
        {
            var error = CancelFuturesOrderOptions.ValidateRequest(request, this);
            if (error != null)
                return HttpResult.Fail<SharedId>(Exchange, error);

            return await CancelAsync(request, false, ct).ConfigureAwait(false);
        }

        #endregion

        #region Get Futures Order By Client Order Id

        public GetFuturesOrderByClientOrderIdOptions GetFuturesOrderByClientOrderIdOptions { get; } = new GetFuturesOrderByClientOrderIdOptions(_exchangeName, true)
        {
            RequestNotes = "Only open orders can be looked up by numeric client ID."
        };

        async Task<IExchangeCallResult<SharedFuturesOrder>> IGetFuturesOrderByClientOrderId.GetFuturesOrderByClientOrderIdAsync(GetOrderRequest request, CancellationToken ct)
            => await GetFuturesOrderByClientOrderIdAsync(request, ct).ConfigureAwait(false);

        public async Task<HttpResult<SharedFuturesOrder>> GetFuturesOrderByClientOrderIdAsync(GetOrderRequest request, CancellationToken ct = default)
        {
            var error = GetFuturesOrderByClientOrderIdOptions.ValidateRequest(request, this);
            if (error != null)
                return HttpResult.Fail<SharedFuturesOrder>(Exchange, error);

            var result = await FindOrderAsync(request, SymbolType.Perpetual, true, ct).ConfigureAwait(false);
            return result.Success ? HttpResult.Ok(result, MapFuturesOrder(result.Data, request.Symbol)) : HttpResult.Fail<SharedFuturesOrder>(result);
        }

        #endregion

        #region Cancel Futures Order By Client Order Id

        public CancelFuturesOrderByClientOrderIdOptions CancelFuturesOrderByClientOrderIdOptions { get; } = new CancelFuturesOrderByClientOrderIdOptions(_exchangeName, true);

        async Task<IExchangeCallResult<SharedId>> ICancelFuturesOrderByClientOrderId.CancelFuturesOrderByClientOrderIdAsync(CancelOrderRequest request, CancellationToken ct)
            => await CancelFuturesOrderByClientOrderIdAsync(request, ct).ConfigureAwait(false);

        public async Task<HttpResult<SharedId>> CancelFuturesOrderByClientOrderIdAsync(CancelOrderRequest request, CancellationToken ct = default)
        {
            var error = CancelFuturesOrderByClientOrderIdOptions.ValidateRequest(request, this);
            if (error != null)
                return HttpResult.Fail<SharedId>(Exchange, error);

            return await CancelAsync(request, true, ct).ConfigureAwait(false);
        }

        #endregion

        #region Cancel All Futures Symbol Orders

        public CancelAllFuturesSymbolOrdersOptions CancelAllFuturesSymbolOrdersOptions { get; } = new CancelAllFuturesSymbolOrdersOptions(_exchangeName, true);

        async Task<IExchangeCallResult> ICancelAllFuturesSymbolOrders.CancelAllFuturesSymbolOrdersAsync(CancelAllSymbolOrdersRequest request, CancellationToken ct)
            => await CancelAllFuturesSymbolOrdersAsync(request, ct).ConfigureAwait(false);

        public async Task<HttpResult> CancelAllFuturesSymbolOrdersAsync(CancelAllSymbolOrdersRequest request, CancellationToken ct = default)
        {
            var error = CancelAllFuturesSymbolOrdersOptions.ValidateRequest(request, this);
            if (error != null)
                return HttpResult.Fail(Exchange, error);

            var result = await _api.Trading.CancelAllOrdersAsync(request.SymbolName(FormatSymbol), ct: ct).ConfigureAwait(false);
            return result.Success ? HttpResult.Ok(result) : HttpResult.Fail(result);
        }

        #endregion

        #region Get Open Futures Orders

        public GetOpenFuturesOrdersOptions GetOpenFuturesOrdersOptions { get; } = new GetOpenFuturesOrdersOptions(_exchangeName, true);

        async Task<IExchangeCallResult<SharedFuturesOrder[]>> IGetOpenFuturesOrders.GetOpenFuturesOrdersAsync(GetOpenOrdersRequest request, CancellationToken ct)
            => await GetOpenFuturesOrdersAsync(request, ct).ConfigureAwait(false);

        public async Task<HttpResult<SharedFuturesOrder[]>> GetOpenFuturesOrdersAsync(GetOpenOrdersRequest request, CancellationToken ct = default)
        {
            var error = GetOpenFuturesOrdersOptions.ValidateRequest(request, this);
            if (error != null)
                return HttpResult.Fail<SharedFuturesOrder[]>(Exchange, error);

            var result = await _api.Trading.GetOpenOrdersAsync(SymbolType.Perpetual, request.Symbol?.GetSymbol(FormatSymbol), ct).ConfigureAwait(false);
            if (!result.Success)
                return HttpResult.Fail<SharedFuturesOrder[]>(result);

            return HttpResult.Ok(result, result.Data.Select(x => MapFuturesOrder(x, request.Symbol)).ToArray());
        }

        #endregion

        #region Get Closed Futures Orders

        public GetFuturesClosedOrdersOptions GetClosedFuturesOrdersOptions { get; } = new GetFuturesClosedOrdersOptions(_exchangeName, true, true, false, 1000);

        async Task<IExchangeCallResult<SharedFuturesOrder[]>> IGetClosedFuturesOrders.GetClosedFuturesOrdersAsync(GetClosedOrdersRequest request, PageRequest? nextPageToken, CancellationToken ct)
            => await GetClosedFuturesOrdersAsync(request, nextPageToken, ct).ConfigureAwait(false);

        public async Task<HttpResult<SharedFuturesOrder[]>> GetClosedFuturesOrdersAsync(GetClosedOrdersRequest request, PageRequest? nextPageToken = null, CancellationToken ct = default)
        {
            var error = GetClosedFuturesOrdersOptions.ValidateRequest(request, this)
                ?? ValidatePage(request.Limit, GetClosedFuturesOrdersOptions.MaxLimit, nextPageToken);
            if (error != null)
                return HttpResult.Fail<SharedFuturesOrder[]>(Exchange, error);

            var limit = request.Limit ?? 100;
            var direction = request.Direction ?? DataDirection.Descending;
            var result = await _api.Trading.GetOrderHistoryAsync(SymbolType.Perpetual, request.SymbolName(FormatSymbol),
                sortDirection: Sort(direction), limit: limit, offset: nextPageToken?.Offset, ct: ct).ConfigureAwait(false);
            if (!result.Success)
                return HttpResult.Fail<SharedFuturesOrder[]>(result);

            var data = ExchangeHelpers.ApplyFilter(result.Data, x => x.CreateTime, request.StartTime, request.EndTime, direction)
                .Where(x => BackpackSharedMapping.MapStatus(x.Status) != SharedOrderStatus.Open)
                .Select(x => MapFuturesOrder(x, request.Symbol)).ToArray();
            return HttpResult.Ok(result, data, NextOffset(nextPageToken, result.Data.Length, limit));
        }

        #endregion

        #region Get Futures Order Trades

        public GetFuturesOrderTradesOptions GetFuturesOrderTradesOptions { get; } = new GetFuturesOrderTradesOptions(_exchangeName, true);

        async Task<IExchangeCallResult<SharedUserTrade[]>> IGetFuturesOrderTrades.GetFuturesOrderTradesAsync(GetOrderTradesRequest request, CancellationToken ct)
            => await GetFuturesOrderTradesAsync(request, ct).ConfigureAwait(false);

        public async Task<HttpResult<SharedUserTrade[]>> GetFuturesOrderTradesAsync(GetOrderTradesRequest request, CancellationToken ct = default)
        {
            var error = GetFuturesOrderTradesOptions.ValidateRequest(request, this);
            if (error != null)
                return HttpResult.Fail<SharedUserTrade[]>(Exchange, error);

            return await GetOrderTradesAsync(request, SymbolType.Perpetual, ct).ConfigureAwait(false);
        }

        #endregion

        #region Get Futures User Trade History

        public GetFuturesUserTradeHistoryOptions GetFuturesUserTradeHistoryOptions { get; } = new GetFuturesUserTradeHistoryOptions(_exchangeName, true, true, true, 1000);

        async Task<IExchangeCallResult<SharedUserTrade[]>> IGetFuturesUserTradeHistory.GetFuturesUserTradeHistoryAsync(GetUserTradesRequest request, PageRequest? nextPageToken, CancellationToken ct)
            => await GetFuturesUserTradeHistoryAsync(request, nextPageToken, ct).ConfigureAwait(false);

        public async Task<HttpResult<SharedUserTrade[]>> GetFuturesUserTradeHistoryAsync(GetUserTradesRequest request, PageRequest? nextPageToken = null, CancellationToken ct = default)
        {
            var error = GetFuturesUserTradeHistoryOptions.ValidateRequest(request, this)
                ?? ValidatePage(request.Limit, GetFuturesUserTradeHistoryOptions.MaxLimit, nextPageToken);
            if (error != null)
                return HttpResult.Fail<SharedUserTrade[]>(Exchange, error);

            return await GetUserTradesAsync(request, SymbolType.Perpetual, nextPageToken, ct).ConfigureAwait(false);
        }

        #endregion

        #region Place Futures Order

        public PlaceFuturesOrderOptions PlaceFuturesOrderOptions { get; } = new PlaceFuturesOrderOptions(_exchangeName, true)
        {
            ParameterRuleOverrides = [
                RequestParameterRuleOverride<PlaceFuturesOrderRequest>.NotSupported(x => x.Leverage),
                RequestParameterRuleOverride<PlaceFuturesOrderRequest>.NotSupported(x => x.MarginMode),
                RequestParameterRuleOverride<PlaceFuturesOrderRequest>.NotSupported(x => x.PositionSide)
            ]
        };

        async Task<IExchangeCallResult<SharedId>> IPlaceFuturesOrder.PlaceFuturesOrderAsync(PlaceFuturesOrderRequest request, CancellationToken ct)
            => await PlaceFuturesOrderAsync(request, ct).ConfigureAwait(false);

        public async Task<HttpResult<SharedId>> PlaceFuturesOrderAsync(PlaceFuturesOrderRequest request, CancellationToken ct = default)
        {
            var error = PlaceFuturesOrderOptions.ValidateRequest(request, this);
            if (error != null)
                return HttpResult.Fail<SharedId>(Exchange, error);

            var order = CreateOrder(request);
            if (!order.Success)
                return HttpResult.Fail<SharedId>(Exchange, order.Error!);

            return await PlaceAsync(order.Data, ct).ConfigureAwait(false);
        }

        #endregion

        #region Place Multiple Futures Orders

        public PlaceMultipleFuturesOrdersOptions PlaceMultipleFuturesOrdersOptions { get; } = new PlaceMultipleFuturesOrdersOptions(_exchangeName);

        async Task<IExchangeCallResult<CallResult<SharedId>[]>> IPlaceMultipleFuturesOrders.PlaceMultipleFuturesOrdersAsync(PlaceMultipleFuturesOrdersRequest request, CancellationToken ct)
            => await PlaceMultipleFuturesOrdersAsync(request, ct).ConfigureAwait(false);

        public async Task<HttpResult<CallResult<SharedId>[]>> PlaceMultipleFuturesOrdersAsync(PlaceMultipleFuturesOrdersRequest request, CancellationToken ct = default)
        {
            var error = PlaceMultipleFuturesOrdersOptions.ValidateRequest(request, this);
            if (error != null)
                return HttpResult.Fail<CallResult<SharedId>[]>(Exchange, error);

            return await PlaceBatchAsync(request.Orders.Select(CreateOrder), ct).ConfigureAwait(false);
        }

        #endregion

        public SharedFeeDeductionType FuturesFeeDeductionType => SharedFeeDeductionType.AddToCost;
        public SharedFeeAssetType FuturesFeeAssetType => SharedFeeAssetType.QuoteAsset;
        public SharedOrderType[] FuturesSupportedOrderTypes { get; } = [SharedOrderType.Limit, SharedOrderType.LimitMaker, SharedOrderType.Market];
        public SharedTimeInForce[] FuturesSupportedTimeInForce { get; } = [SharedTimeInForce.GoodTillCanceled, SharedTimeInForce.ImmediateOrCancel, SharedTimeInForce.FillOrKill];
        public SharedQuantitySupport FuturesSupportedOrderQuantity { get; } = new SharedQuantitySupport(
            SharedQuantityType.BaseAsset, SharedQuantityType.BaseAsset, SharedQuantityType.BaseAndQuoteAsset, SharedQuantityType.BaseAndQuoteAsset);
        public int? MaxFuturesOrdersPerRequest => 50;
        public bool PlaceMultipleFuturesOrdersAllowsMultipleSymbols => true;

        private SharedFuturesOrder MapFuturesOrder(BackpackOrder order, SharedSymbol? symbol)
            => new SharedFuturesOrder(symbol ?? ParseSymbol(order.Symbol), order.Symbol, order.Id,
                order.OrderType == OrderType.Market ? SharedOrderType.Market : order.PostOnly == true ? SharedOrderType.LimitMaker : SharedOrderType.Limit,
                order.Side == OrderSide.Buy ? SharedOrderSide.Buy : SharedOrderSide.Sell, BackpackSharedMapping.MapStatus(order.Status), order.CreateTime)
            {
                ClientOrderId = order.ClientId?.ToString(CultureInfo.InvariantCulture),
                OrderPrice = order.Price,
                OrderQuantity = new SharedOrderQuantity(order.Quantity ?? order.TriggerQuantity, order.QuoteQuantity),
                QuantityFilled = new SharedOrderQuantity(order.ExecutedQuantity, order.ExecutedQuoteQuantity),
                IsTriggerOrder = order.TriggerPrice.HasValue,
                TriggerPrice = order.TriggerPrice,
                ReduceOnly = order.ReduceOnly,
                StopLossPrice = order.StopLossTriggerPrice,
                TakeProfitPrice = order.TakeProfitTriggerPrice,
                TimeInForce = order.TimeInForce switch
                {
                    TimeInForce.ImmediateOrCancel => SharedTimeInForce.ImmediateOrCancel,
                    TimeInForce.FillOrKill => SharedTimeInForce.FillOrKill,
                    _ => SharedTimeInForce.GoodTillCanceled
                }
            };
    }
}
