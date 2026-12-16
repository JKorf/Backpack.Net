using Backpack.Net.Enums;
using Backpack.Net.Objects.Models;
using CryptoExchange.Net.Objects;
using CryptoExchange.Net.SharedApis;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Backpack.Net.Clients.ExchangeApi
{
    internal partial class BackpackRestClientExchangeSharedApi
    {
        public string GenerateClientOrderId() => BitConverter.ToUInt32(Guid.NewGuid().ToByteArray(), 0).ToString(CultureInfo.InvariantCulture);

        private static bool TryClientId(string text, out uint id)
            => uint.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out id);

        private static ArgumentError InvalidClientId()
            => ArgumentError.Invalid("ClientOrderId", "Backpack requires an unsigned 32-bit integer");

        private async Task<HttpResult<BackpackOrder>> FindOrderAsync(GetOrderRequest request, SymbolType type, bool byClientId, CancellationToken ct)
        {
            var symbol = request.SymbolName(FormatSymbol);
            if (byClientId)
            {
                if (!TryClientId(request.OrderId, out var id))
                    return HttpResult.Fail<BackpackOrder>(Exchange, InvalidClientId());

                return await _api.Trading.GetOpenOrderAsync(symbol, clientId: id, ct: ct).ConfigureAwait(false);
            }

            var open = await _api.Trading.GetOpenOrderAsync(symbol, request.OrderId, ct: ct).ConfigureAwait(false);
            if (open.Success || open.Error!.ErrorCode != "RESOURCE_NOT_FOUND")
                return open;

            var history = await _api.Trading.GetOrderHistoryAsync(type, symbol, request.OrderId, limit: 1, ct: ct).ConfigureAwait(false);
            if (!history.Success)
                return HttpResult.Fail<BackpackOrder>(history);

            var order = history.Data.FirstOrDefault(x => x.Id == request.OrderId);
            return order == null ? open : HttpResult.Ok(history, order);
        }

        private async Task<HttpResult<SharedId>> CancelAsync(CancelOrderRequest request, bool byClientId, CancellationToken ct)
        {
            long? clientId = null;
            if (byClientId)
            {
                if (!TryClientId(request.OrderId, out var id))
                    return HttpResult.Fail<SharedId>(Exchange, InvalidClientId());
                clientId = id;
            }

            var result = await _api.Trading.CancelOrderAsync(request.SymbolName(FormatSymbol),
                byClientId ? null : request.OrderId, clientId, ct).ConfigureAwait(false);
            if (!result.Success)
                return HttpResult.Fail<SharedId>(result);

            // An accepted cancellation by client ID may not include an exchange order ID.
            return HttpResult.Ok(result, new SharedId(result.Data?.Id ?? (byClientId ? null : request.OrderId)));
        }

        private CallResult<BackpackOrderRequest> CreateOrder(PlaceSpotOrderRequest request)
        {
            if (request.Symbol?.TradingMode != TradingMode.Spot)
                return CallResult.Fail<BackpackOrderRequest>(ArgumentError.Invalid(nameof(request.Symbol), "Expected a spot symbol"));

            return CreateOrder(request.SymbolName(FormatSymbol), request.Side, request.OrderType, request.Quantity, request.Price,
                request.TimeInForce, request.ClientOrderId);
        }

        private CallResult<BackpackOrderRequest> CreateOrder(PlaceFuturesOrderRequest request)
        {
            if (request.Symbol?.TradingMode != TradingMode.PerpetualLinear)
                return CallResult.Fail<BackpackOrderRequest>(ArgumentError.Invalid(nameof(request.Symbol), "Expected a linear perpetual symbol"));

            if (request.Leverage != null || request.MarginMode != null || request.PositionSide != null)
                return CallResult.Fail<BackpackOrderRequest>(ArgumentError.Invalid(nameof(request), "Per-order leverage, margin mode and position side are not supported"));

            return CreateOrder(request.SymbolName(FormatSymbol), request.Side, request.OrderType, request.Quantity, request.Price,
                request.TimeInForce, request.ClientOrderId, request.ReduceOnly, request.StopLossPrice, request.TakeProfitPrice);
        }

        private static CallResult<BackpackOrderRequest> CreateOrder(string symbol, SharedOrderSide side, SharedOrderType type,
            SharedQuantity? quantity, decimal? price, SharedTimeInForce? timeInForce, string? clientOrderId,
            bool? reduceOnly = null, decimal? stopLoss = null, decimal? takeProfit = null)
        {
            var market = type == SharedOrderType.Market;
            if (quantity == null || quantity.IsZero || quantity.QuantityInContracts.HasValue ||
                quantity.QuantityInBaseAsset.HasValue == quantity.QuantityInQuoteAsset.HasValue || (!market && !quantity.QuantityInBaseAsset.HasValue))
                return CallResult.Fail<BackpackOrderRequest>(ArgumentError.Invalid(nameof(quantity), "Provide a positive base quantity or a quote quantity for market orders"));
            if (market ? price != null : !(price > 0))
                return CallResult.Fail<BackpackOrderRequest>(ArgumentError.Invalid(nameof(price), "Specify a positive price for limit orders only"));

            long? clientId = null;
            if (clientOrderId != null)
            {
                if (!TryClientId(clientOrderId, out var id))
                    return CallResult.Fail<BackpackOrderRequest>(InvalidClientId());
                clientId = id;
            }

            return CallResult.Ok(new BackpackOrderRequest(symbol, side == SharedOrderSide.Buy ? OrderSide.Buy : OrderSide.Sell,
                market ? OrderType.Market : OrderType.Limit)
            {
                ClientId = clientId,
                Quantity = quantity.QuantityInBaseAsset,
                QuoteQuantity = quantity.QuantityInQuoteAsset,
                Price = price,
                PostOnly = type == SharedOrderType.LimitMaker ? true : null,
                TimeInForce = timeInForce switch
                {
                    SharedTimeInForce.ImmediateOrCancel => Enums.TimeInForce.ImmediateOrCancel,
                    SharedTimeInForce.FillOrKill => Enums.TimeInForce.FillOrKill,
                    SharedTimeInForce.GoodTillCanceled => Enums.TimeInForce.GoodTillCanceled,
                    _ => null
                },
                ReduceOnly = reduceOnly,
                StopLossTriggerPrice = stopLoss,
                TakeProfitTriggerPrice = takeProfit
            });
        }

        private async Task<HttpResult<SharedId>> PlaceAsync(BackpackOrderRequest order, CancellationToken ct)
        {
            var result = await _api.Trading.PlaceOrderAsync(order.Symbol, order.Side, order.OrderType, order.Quantity,
                order.Price, order.QuoteQuantity, order.ClientId, order.TimeInForce, order.PostOnly, order.ReduceOnly,
                stopLossTriggerPrice: order.StopLossTriggerPrice, takeProfitTriggerPrice: order.TakeProfitTriggerPrice, ct: ct).ConfigureAwait(false);
            return result.Success ? HttpResult.Ok(result, new SharedId(result.Data.Id)) : HttpResult.Fail<SharedId>(result);
        }

        private async Task<HttpResult<CallResult<SharedId>[]>> PlaceBatchAsync(IEnumerable<CallResult<BackpackOrderRequest>> orders, CancellationToken ct)
        {
            var batch = new List<BackpackOrderRequest>();
            foreach (var order in orders)
            {
                if (!order.Success)
                    return HttpResult.Fail<CallResult<SharedId>[]>(Exchange, order.Error!);
                batch.Add(order.Data);
            }

            var result = await _api.Trading.PlaceMultipleOrdersAsync(batch, ct).ConfigureAwait(false);
            if (!result.Success)
                return HttpResult.Fail<CallResult<SharedId>[]>(result);

            return HttpResult.Ok(result, result.Data.Select(x => x.Success
                ? CallResult.Ok(new SharedId(x.Data.Id))
                : CallResult.Fail<SharedId>(x.Error!)).ToArray());
        }

        private async Task<HttpResult<SharedUserTrade[]>> GetOrderTradesAsync(GetOrderTradesRequest request, SymbolType type, CancellationToken ct)
        {
            var symbol = request.SymbolName(FormatSymbol);
            var trades = new List<SharedUserTrade>();
            const int limit = 1000;
            while (true)
            {
                var result = await _api.Trading.GetUserTradesAsync(type, symbol, request.OrderId, sortDirection: SortDirection.Ascending,
                    limit: limit, offset: trades.Count, ct: ct).ConfigureAwait(false);
                if (!result.Success)
                    return HttpResult.Fail<SharedUserTrade[]>(result);

                trades.AddRange(result.Data.Select(x => MapUserTrade(x, request.Symbol!)));
                if (result.Data.Length < limit)
                    return HttpResult.Ok(result, trades.ToArray());
            }
        }

        private async Task<HttpResult<SharedUserTrade[]>> GetUserTradesAsync(GetUserTradesRequest request, SymbolType type, PageRequest? page, CancellationToken ct)
        {
            var limit = request.Limit ?? 100;
            var direction = request.Direction ?? DataDirection.Descending;
            var result = await _api.Trading.GetUserTradesAsync(type, request.SymbolName(FormatSymbol), sortDirection: Sort(direction),
                startTime: request.StartTime, endTime: request.EndTime, limit: limit, offset: page?.Offset, ct: ct).ConfigureAwait(false);
            if (!result.Success)
                return HttpResult.Fail<SharedUserTrade[]>(result);

            return HttpResult.Ok(result, result.Data.Select(x => MapUserTrade(x, request.Symbol!)).ToArray(),
                NextOffset(page, result.Data.Length, limit));
        }

        private static SharedUserTrade MapUserTrade(BackpackUserTrade trade, SharedSymbol symbol)
            => new SharedUserTrade(symbol, trade.Symbol, trade.OrderId, trade.TradeId?.ToString(CultureInfo.InvariantCulture) ?? string.Empty,
                trade.Side == OrderSide.Buy ? SharedOrderSide.Buy : SharedOrderSide.Sell, new SharedOrderQuantity(trade.Quantity),
                trade.Price, trade.Timestamp)
            {
                ClientOrderId = trade.ClientId,
                Fee = trade.Fee,
                FeeAsset = trade.FeeAsset,
                Role = trade.IsMaker ? SharedRole.Maker : SharedRole.Taker
            };
    }
}
