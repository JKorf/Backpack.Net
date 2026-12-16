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
        #region Get Spot Order

        public GetSpotOrderOptions GetSpotOrderOptions { get; } = new GetSpotOrderOptions(_exchangeName, true);

        async Task<IExchangeCallResult<SharedSpotOrder>> IGetSpotOrder.GetSpotOrderAsync(GetOrderRequest request, CancellationToken ct)
            => await GetSpotOrderAsync(request, ct).ConfigureAwait(false);

        public async Task<HttpResult<SharedSpotOrder>> GetSpotOrderAsync(GetOrderRequest request, CancellationToken ct = default)
        {
            var error = GetSpotOrderOptions.ValidateRequest(request, this);
            if (error != null)
                return HttpResult.Fail<SharedSpotOrder>(Exchange, error);

            var result = await FindOrderAsync(request, SymbolType.Spot, false, ct).ConfigureAwait(false);
            return result.Success ? HttpResult.Ok(result, MapSpotOrder(result.Data, request.Symbol)) : HttpResult.Fail<SharedSpotOrder>(result);
        }

        #endregion

        #region Cancel Spot Order

        public CancelSpotOrderOptions CancelSpotOrderOptions { get; } = new CancelSpotOrderOptions(_exchangeName, true);

        async Task<IExchangeCallResult<SharedId>> ICancelSpotOrder.CancelSpotOrderAsync(CancelOrderRequest request, CancellationToken ct)
            => await CancelSpotOrderAsync(request, ct).ConfigureAwait(false);

        public async Task<HttpResult<SharedId>> CancelSpotOrderAsync(CancelOrderRequest request, CancellationToken ct = default)
        {
            var error = CancelSpotOrderOptions.ValidateRequest(request, this);
            if (error != null)
                return HttpResult.Fail<SharedId>(Exchange, error);

            return await CancelAsync(request, false, ct).ConfigureAwait(false);
        }

        #endregion

        #region Get Spot Order By Client Order Id

        public GetSpotOrderByClientOrderIdOptions GetSpotOrderByClientOrderIdOptions { get; } = new GetSpotOrderByClientOrderIdOptions(_exchangeName, true)
        {
            RequestNotes = "Only open orders can be looked up by numeric client ID."
        };

        async Task<IExchangeCallResult<SharedSpotOrder>> IGetSpotOrderByClientOrderId.GetSpotOrderByClientOrderIdAsync(GetOrderRequest request, CancellationToken ct)
            => await GetSpotOrderByClientOrderIdAsync(request, ct).ConfigureAwait(false);

        public async Task<HttpResult<SharedSpotOrder>> GetSpotOrderByClientOrderIdAsync(GetOrderRequest request, CancellationToken ct = default)
        {
            var error = GetSpotOrderByClientOrderIdOptions.ValidateRequest(request, this);
            if (error != null)
                return HttpResult.Fail<SharedSpotOrder>(Exchange, error);

            var result = await FindOrderAsync(request, SymbolType.Spot, true, ct).ConfigureAwait(false);
            return result.Success ? HttpResult.Ok(result, MapSpotOrder(result.Data, request.Symbol)) : HttpResult.Fail<SharedSpotOrder>(result);
        }

        #endregion

        #region Cancel Spot Order By Client Order Id

        public CancelSpotOrderByClientOrderIdOptions CancelSpotOrderByClientOrderIdOptions { get; } = new CancelSpotOrderByClientOrderIdOptions(_exchangeName, true);

        async Task<IExchangeCallResult<SharedId>> ICancelSpotOrderByClientOrderId.CancelSpotOrderByClientOrderIdAsync(CancelOrderRequest request, CancellationToken ct)
            => await CancelSpotOrderByClientOrderIdAsync(request, ct).ConfigureAwait(false);

        public async Task<HttpResult<SharedId>> CancelSpotOrderByClientOrderIdAsync(CancelOrderRequest request, CancellationToken ct = default)
        {
            var error = CancelSpotOrderByClientOrderIdOptions.ValidateRequest(request, this);
            if (error != null)
                return HttpResult.Fail<SharedId>(Exchange, error);

            return await CancelAsync(request, true, ct).ConfigureAwait(false);
        }

        #endregion

        #region Cancel All Spot Symbol Orders

        public CancelAllSpotSymbolOrdersOptions CancelAllSpotSymbolOrdersOptions { get; } = new CancelAllSpotSymbolOrdersOptions(_exchangeName, true);

        async Task<IExchangeCallResult> ICancelAllSpotSymbolOrders.CancelAllSpotSymbolOrdersAsync(CancelAllSymbolOrdersRequest request, CancellationToken ct)
            => await CancelAllSpotSymbolOrdersAsync(request, ct).ConfigureAwait(false);

        public async Task<HttpResult> CancelAllSpotSymbolOrdersAsync(CancelAllSymbolOrdersRequest request, CancellationToken ct = default)
        {
            var error = CancelAllSpotSymbolOrdersOptions.ValidateRequest(request, this);
            if (error != null)
                return HttpResult.Fail(Exchange, error);

            var result = await _api.Trading.CancelAllOrdersAsync(request.SymbolName(FormatSymbol), ct: ct).ConfigureAwait(false);
            return result.Success ? HttpResult.Ok(result) : HttpResult.Fail(result);
        }

        #endregion

        #region Get Open Spot Orders

        public GetOpenSpotOrdersOptions GetOpenSpotOrdersOptions { get; } = new GetOpenSpotOrdersOptions(_exchangeName, true);

        async Task<IExchangeCallResult<SharedSpotOrder[]>> IGetOpenSpotOrders.GetOpenSpotOrdersAsync(GetOpenOrdersRequest request, CancellationToken ct)
            => await GetOpenSpotOrdersAsync(request, ct).ConfigureAwait(false);

        public async Task<HttpResult<SharedSpotOrder[]>> GetOpenSpotOrdersAsync(GetOpenOrdersRequest request, CancellationToken ct = default)
        {
            var error = GetOpenSpotOrdersOptions.ValidateRequest(request, this);
            if (error != null)
                return HttpResult.Fail<SharedSpotOrder[]>(Exchange, error);

            var result = await _api.Trading.GetOpenOrdersAsync(SymbolType.Spot, request.Symbol?.GetSymbol(FormatSymbol), ct).ConfigureAwait(false);
            if (!result.Success)
                return HttpResult.Fail<SharedSpotOrder[]>(result);

            return HttpResult.Ok(result, result.Data.Select(x => MapSpotOrder(x, request.Symbol)).ToArray());
        }

        #endregion

        #region Get Closed Spot Orders

        public GetSpotClosedOrdersOptions GetClosedSpotOrdersOptions { get; } = new GetSpotClosedOrdersOptions(_exchangeName, true, true, false, 1000);

        async Task<IExchangeCallResult<SharedSpotOrder[]>> IGetClosedSpotOrders.GetClosedSpotOrdersAsync(GetClosedOrdersRequest request, PageRequest? nextPageToken, CancellationToken ct)
            => await GetClosedSpotOrdersAsync(request, nextPageToken, ct).ConfigureAwait(false);

        public async Task<HttpResult<SharedSpotOrder[]>> GetClosedSpotOrdersAsync(GetClosedOrdersRequest request, PageRequest? nextPageToken = null, CancellationToken ct = default)
        {
            var error = GetClosedSpotOrdersOptions.ValidateRequest(request, this)
                ?? ValidatePage(request.Limit, GetClosedSpotOrdersOptions.MaxLimit, nextPageToken);
            if (error != null)
                return HttpResult.Fail<SharedSpotOrder[]>(Exchange, error);

            var limit = request.Limit ?? 100;
            var direction = request.Direction ?? DataDirection.Descending;
            var result = await _api.Trading.GetOrderHistoryAsync(SymbolType.Spot, request.SymbolName(FormatSymbol),
                sortDirection: Sort(direction), limit: limit, offset: nextPageToken?.Offset, ct: ct).ConfigureAwait(false);
            if (!result.Success)
                return HttpResult.Fail<SharedSpotOrder[]>(result);

            var data = ExchangeHelpers.ApplyFilter(result.Data, x => x.CreateTime, request.StartTime, request.EndTime, direction)
                .Where(x => BackpackSharedMapping.MapStatus(x.Status) != SharedOrderStatus.Open)
                .Select(x => MapSpotOrder(x, request.Symbol)).ToArray();
            return HttpResult.Ok(result, data, NextOffset(nextPageToken, result.Data.Length, limit));
        }

        #endregion

        #region Get Spot Order Trades

        public GetSpotOrderTradesOptions GetSpotOrderTradesOptions { get; } = new GetSpotOrderTradesOptions(_exchangeName, true);

        async Task<IExchangeCallResult<SharedUserTrade[]>> IGetSpotOrderTrades.GetSpotOrderTradesAsync(GetOrderTradesRequest request, CancellationToken ct)
            => await GetSpotOrderTradesAsync(request, ct).ConfigureAwait(false);

        public async Task<HttpResult<SharedUserTrade[]>> GetSpotOrderTradesAsync(GetOrderTradesRequest request, CancellationToken ct = default)
        {
            var error = GetSpotOrderTradesOptions.ValidateRequest(request, this);
            if (error != null)
                return HttpResult.Fail<SharedUserTrade[]>(Exchange, error);

            return await GetOrderTradesAsync(request, SymbolType.Spot, ct).ConfigureAwait(false);
        }

        #endregion

        #region Get Spot User Trade History

        public GetSpotUserTradeHistoryOptions GetSpotUserTradeHistoryOptions { get; } = new GetSpotUserTradeHistoryOptions(_exchangeName, true, true, true, 1000);

        async Task<IExchangeCallResult<SharedUserTrade[]>> IGetSpotUserTradeHistory.GetSpotUserTradeHistoryAsync(GetUserTradesRequest request, PageRequest? nextPageToken, CancellationToken ct)
            => await GetSpotUserTradeHistoryAsync(request, nextPageToken, ct).ConfigureAwait(false);

        public async Task<HttpResult<SharedUserTrade[]>> GetSpotUserTradeHistoryAsync(GetUserTradesRequest request, PageRequest? nextPageToken = null, CancellationToken ct = default)
        {
            var error = GetSpotUserTradeHistoryOptions.ValidateRequest(request, this)
                ?? ValidatePage(request.Limit, GetSpotUserTradeHistoryOptions.MaxLimit, nextPageToken);
            if (error != null)
                return HttpResult.Fail<SharedUserTrade[]>(Exchange, error);

            return await GetUserTradesAsync(request, SymbolType.Spot, nextPageToken, ct).ConfigureAwait(false);
        }

        #endregion

        #region Place Spot Order

        public PlaceSpotOrderOptions PlaceSpotOrderOptions { get; } = new PlaceSpotOrderOptions(_exchangeName);

        async Task<IExchangeCallResult<SharedId>> IPlaceSpotOrder.PlaceSpotOrderAsync(PlaceSpotOrderRequest request, CancellationToken ct)
            => await PlaceSpotOrderAsync(request, ct).ConfigureAwait(false);

        public async Task<HttpResult<SharedId>> PlaceSpotOrderAsync(PlaceSpotOrderRequest request, CancellationToken ct = default)
        {
            var error = PlaceSpotOrderOptions.ValidateRequest(request, this);
            if (error != null)
                return HttpResult.Fail<SharedId>(Exchange, error);

            var order = CreateOrder(request);
            if (!order.Success)
                return HttpResult.Fail<SharedId>(Exchange, order.Error!);

            return await PlaceAsync(order.Data, ct).ConfigureAwait(false);
        }

        #endregion

        #region Place Multiple Spot Orders

        public PlaceMultipleSpotOrdersOptions PlaceMultipleSpotOrdersOptions { get; } = new PlaceMultipleSpotOrdersOptions(_exchangeName);

        async Task<IExchangeCallResult<CallResult<SharedId>[]>> IPlaceMultipleSpotOrders.PlaceMultipleSpotOrdersAsync(PlaceMultipleSpotOrdersRequest request, CancellationToken ct)
            => await PlaceMultipleSpotOrdersAsync(request, ct).ConfigureAwait(false);

        public async Task<HttpResult<CallResult<SharedId>[]>> PlaceMultipleSpotOrdersAsync(PlaceMultipleSpotOrdersRequest request, CancellationToken ct = default)
        {
            var error = PlaceMultipleSpotOrdersOptions.ValidateRequest(request, this);
            if (error != null)
                return HttpResult.Fail<CallResult<SharedId>[]>(Exchange, error);

            return await PlaceBatchAsync(request.Orders.Select(CreateOrder), ct).ConfigureAwait(false);
        }

        #endregion

        public SharedFeeDeductionType SpotFeeDeductionType => SharedFeeDeductionType.DeductFromOutput;
        public SharedFeeAssetType SpotFeeAssetType => SharedFeeAssetType.Variable;
        public SharedOrderType[] SpotSupportedOrderTypes { get; } = [SharedOrderType.Limit, SharedOrderType.LimitMaker, SharedOrderType.Market];
        public SharedTimeInForce[] SpotSupportedTimeInForce { get; } = [SharedTimeInForce.GoodTillCanceled, SharedTimeInForce.ImmediateOrCancel, SharedTimeInForce.FillOrKill];
        public SharedQuantitySupport SpotSupportedOrderQuantity { get; } = new SharedQuantitySupport(
            SharedQuantityType.BaseAsset, SharedQuantityType.BaseAsset, SharedQuantityType.BaseAndQuoteAsset, SharedQuantityType.BaseAndQuoteAsset);
        public int? MaxSpotOrdersPerRequest => 50;
        public bool PlaceMultipleSpotOrdersAllowsMultipleSymbols => true;

        private SharedSpotOrder MapSpotOrder(BackpackOrder order, SharedSymbol? symbol)
            => new SharedSpotOrder(symbol ?? ParseSymbol(order.Symbol), order.Symbol, order.Id,
                order.OrderType == OrderType.Market ? SharedOrderType.Market : order.PostOnly == true ? SharedOrderType.LimitMaker : SharedOrderType.Limit,
                order.Side == OrderSide.Buy ? SharedOrderSide.Buy : SharedOrderSide.Sell, BackpackSharedMapping.MapStatus(order.Status), order.CreateTime)
            {
                ClientOrderId = order.ClientId?.ToString(CultureInfo.InvariantCulture),
                OrderPrice = order.Price,
                OrderQuantity = new SharedOrderQuantity(order.Quantity ?? order.TriggerQuantity, order.QuoteQuantity),
                QuantityFilled = new SharedOrderQuantity(order.ExecutedQuantity, order.ExecutedQuoteQuantity),
                IsTriggerOrder = order.TriggerPrice.HasValue,
                TriggerPrice = order.TriggerPrice,
                TimeInForce = order.TimeInForce switch
                {
                    TimeInForce.ImmediateOrCancel => SharedTimeInForce.ImmediateOrCancel,
                    TimeInForce.FillOrKill => SharedTimeInForce.FillOrKill,
                    _ => SharedTimeInForce.GoodTillCanceled
                }
            };
    }
}
