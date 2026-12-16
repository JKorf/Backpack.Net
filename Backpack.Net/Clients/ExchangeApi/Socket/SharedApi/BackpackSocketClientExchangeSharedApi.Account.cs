using Backpack.Net.Enums;
using Backpack.Net.Objects.Models;
using CryptoExchange.Net.Objects;
using CryptoExchange.Net.Objects.Sockets;
using CryptoExchange.Net.SharedApis;
using System;
using System.Globalization;
using System.Threading;
using System.Threading.Tasks;

namespace Backpack.Net.Clients.ExchangeApi
{
    internal partial class BackpackSocketClientExchangeSharedApi
    {
        #region Subscribe To Balance Updates

        public SubscribeBalanceOptions SubscribeBalanceOptions { get; } = new SubscribeBalanceOptions(_exchangeName, true);

        public async Task<WebSocketResult<UpdateSubscription>> SubscribeToBalanceUpdatesAsync(
            SubscribeBalancesRequest request, Action<DataEvent<SharedBalance[]>> handler, CancellationToken ct = default)
        {
            var error = SubscribeBalanceOptions.ValidateRequest(request, this);
            if (error != null)
                return WebSocketResult.Fail<UpdateSubscription>(Exchange, error);

            return await _api.SubscribeToBalanceUpdatesAsync(update =>
            {
                var data = update.Data;
                handler(update.ToType(new[]
                {
                    new SharedBalance(SupportedTradingModes, data.Asset, data.Available, data.Available + data.Locked + data.Staked)
                }));
            }, ct).ConfigureAwait(false);
        }

        #endregion

        #region Subscribe To Position Updates

        public SubscribePositionOptions SubscribePositionOptions { get; } = new SubscribePositionOptions(_exchangeName, true);

        public async Task<WebSocketResult<UpdateSubscription>> SubscribeToPositionUpdatesAsync(
            SubscribePositionRequest request, Action<DataEvent<SharedPosition[]>> handler, CancellationToken ct = default)
        {
            var error = SubscribePositionOptions.ValidateRequest(request, this);
            if (error != null)
                return WebSocketResult.Fail<UpdateSubscription>(Exchange, error);

            return await _api.SubscribeToPositionUpdatesAsync(update =>
            {
                var data = update.Data;
                var symbol = BackpackSharedMapping.ParseSymbol(data.Symbol, _api.EnvironmentName);
                if (symbol?.TradingMode != TradingMode.PerpetualLinear)
                    return;

                var quantity = data.EventType == StreamEventType.PositionClosed ? 0m : data.NetQuantity;
                handler(update.ToType(new[]
                {
                    new SharedPosition(symbol, data.Symbol, new SharedOrderQuantity(quantity.HasValue ? Math.Abs(quantity.Value) : null), data.Timestamp)
                    {
                        Id = data.PositionId.ToString(CultureInfo.InvariantCulture),
                        PositionMode = SharedPositionMode.OneWay,
                        PositionSide = quantity < 0 ? SharedPositionSide.Short : SharedPositionSide.Long,
                        AverageOpenPrice = data.EntryPrice,
                        UnrealizedPnl = data.UnrealizedPnl
                    }
                }));
            }, ct).ConfigureAwait(false);
        }

        #endregion

        #region Subscribe To Spot Order Updates

        public SubscribeSpotOrderOptions SubscribeSpotOrderOptions { get; } = new SubscribeSpotOrderOptions(_exchangeName, true);

        public async Task<WebSocketResult<UpdateSubscription>> SubscribeToSpotOrderUpdatesAsync(
            SubscribeSpotOrderRequest request, Action<DataEvent<SharedSpotOrderUpdate[]>> handler, CancellationToken ct = default)
        {
            var error = SubscribeSpotOrderOptions.ValidateRequest(request, this);
            if (error != null)
                return WebSocketResult.Fail<UpdateSubscription>(Exchange, error);

            return await _api.SubscribeToOrderUpdatesAsync(update =>
            {
                var data = update.Data;
                var symbol = BackpackSharedMapping.ParseSymbol(data.Symbol, _api.EnvironmentName);
                if (symbol?.TradingMode != TradingMode.Spot)
                    return;

                handler(update.ToType(new[]
                {
                    new SharedSpotOrderUpdate(symbol, data.Symbol, data.Id, GetOrderType(data),
                        data.Side == OrderSide.Buy ? SharedOrderSide.Buy : SharedOrderSide.Sell,
                        BackpackSharedMapping.MapStatus(data.Status), data.EventType == StreamEventType.OrderAccepted ? data.Timestamp : null)
                    {
                        ClientOrderId = data.ClientId?.ToString(CultureInfo.InvariantCulture),
                        OrderPrice = data.Price,
                        OrderQuantity = new SharedOrderQuantity(data.Quantity ?? data.TriggerQuantity, data.QuoteQuantity),
                        QuantityFilled = new SharedOrderQuantity(data.ExecutedQuantity, data.ExecutedQuoteQuantity),
                        IsTriggerOrder = data.TriggerPrice.HasValue,
                        TriggerPrice = data.TriggerPrice,
                        UpdateTime = data.Timestamp,
                        TimeInForce = GetTimeInForce(data.TimeInForce),
                        LastTrade = GetLastTrade(data, symbol)
                    }
                }));
            }, ct).ConfigureAwait(false);
        }

        #endregion

        #region Subscribe To Futures Order Updates

        public SubscribeFuturesOrderOptions SubscribeFuturesOrderOptions { get; } = new SubscribeFuturesOrderOptions(_exchangeName, true);

        public async Task<WebSocketResult<UpdateSubscription>> SubscribeToFuturesOrderUpdatesAsync(
            SubscribeFuturesOrderRequest request, Action<DataEvent<SharedFuturesOrderUpdate[]>> handler, CancellationToken ct = default)
        {
            var error = SubscribeFuturesOrderOptions.ValidateRequest(request, this);
            if (error != null)
                return WebSocketResult.Fail<UpdateSubscription>(Exchange, error);

            return await _api.SubscribeToOrderUpdatesAsync(update =>
            {
                var data = update.Data;
                var symbol = BackpackSharedMapping.ParseSymbol(data.Symbol, _api.EnvironmentName);
                if (symbol?.TradingMode != TradingMode.PerpetualLinear)
                    return;

                handler(update.ToType(new[]
                {
                    new SharedFuturesOrderUpdate(symbol, data.Symbol, data.Id, GetOrderType(data),
                        data.Side == OrderSide.Buy ? SharedOrderSide.Buy : SharedOrderSide.Sell,
                        BackpackSharedMapping.MapStatus(data.Status), data.EventType == StreamEventType.OrderAccepted ? data.Timestamp : null)
                    {
                        ClientOrderId = data.ClientId?.ToString(CultureInfo.InvariantCulture),
                        OrderPrice = data.Price,
                        OrderQuantity = new SharedOrderQuantity(data.Quantity ?? data.TriggerQuantity, data.QuoteQuantity),
                        QuantityFilled = new SharedOrderQuantity(data.ExecutedQuantity, data.ExecutedQuoteQuantity),
                        IsTriggerOrder = data.TriggerPrice.HasValue,
                        TriggerPrice = data.TriggerPrice,
                        ReduceOnly = data.ReduceOnly,
                        StopLossPrice = data.StopLossTriggerPrice,
                        TakeProfitPrice = data.TakeProfitTriggerPrice,
                        UpdateTime = data.Timestamp,
                        TimeInForce = GetTimeInForce(data.TimeInForce),
                        LastTrade = GetLastTrade(data, symbol)
                    }
                }));
            }, ct).ConfigureAwait(false);
        }

        #endregion

        private static SharedOrderType GetOrderType(BackpackOrderUpdate data)
            => data.OrderType == OrderType.Market ? SharedOrderType.Market
                : data.PostOnly == true ? SharedOrderType.LimitMaker : SharedOrderType.Limit;

        private static SharedTimeInForce GetTimeInForce(TimeInForce timeInForce) => timeInForce switch
        {
            TimeInForce.ImmediateOrCancel => SharedTimeInForce.ImmediateOrCancel,
            TimeInForce.FillOrKill => SharedTimeInForce.FillOrKill,
            _ => SharedTimeInForce.GoodTillCanceled
        };

        private static SharedUserTrade? GetLastTrade(BackpackOrderUpdate data, SharedSymbol symbol)
        {
            if (data.EventType != StreamEventType.OrderTrade || !data.TradeId.HasValue || !data.TradePrice.HasValue || !data.TradeQuantity.HasValue)
                return null;

            return new SharedUserTrade(symbol, data.Symbol, data.Id, data.TradeId.Value.ToString(CultureInfo.InvariantCulture),
                data.Side == OrderSide.Buy ? SharedOrderSide.Buy : SharedOrderSide.Sell,
                new SharedOrderQuantity(data.TradeQuantity), data.TradePrice.Value, data.Timestamp)
            {
                ClientOrderId = data.ClientId?.ToString(CultureInfo.InvariantCulture),
                Fee = data.Fee,
                FeeAsset = data.FeeAsset,
                Role = data.IsMaker.HasValue ? data.IsMaker.Value ? SharedRole.Maker : SharedRole.Taker : null
            };
        }
    }
}
