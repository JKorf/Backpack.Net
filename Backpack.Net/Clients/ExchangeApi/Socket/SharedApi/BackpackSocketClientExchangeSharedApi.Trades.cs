using CryptoExchange.Net.Objects;
using CryptoExchange.Net.Objects.Sockets;
using CryptoExchange.Net.SharedApis;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Backpack.Net.Clients.ExchangeApi
{
    internal partial class BackpackSocketClientExchangeSharedApi
    {
        #region Subscribe To Trade Updates

        public SubscribeTradeOptions SubscribeTradeOptions { get; } = new SubscribeTradeOptions(_exchangeName, false)
        {
            SupportsMultipleSymbols = true,
            MaxSymbolCount = BackpackSocketClientExchangeApi.MaxStreamsPerRequest
        };

        public async Task<WebSocketResult<UpdateSubscription>> SubscribeToTradeUpdatesAsync(
            SubscribeTradeRequest request, Action<DataEvent<SharedTrade[]>> handler, CancellationToken ct = default)
        {
            var error = SubscribeTradeOptions.ValidateRequest(request, this);
            if (error != null)
                return WebSocketResult.Fail<UpdateSubscription>(Exchange, error);

            var symbols = GetSymbols(request);
            return await _api.SubscribeToTradeUpdatesAsync(symbols.Keys, update =>
            {
                var data = update.Data;
                symbols.TryGetValue(data.Symbol, out var symbol);
                handler(update.ToType(new[]
                {
                    new SharedTrade(symbol, data.Symbol, new SharedOrderQuantity(data.Quantity), data.Price, data.Timestamp)
                    {
                        Side = data.IsBuyerMaker ? SharedOrderSide.Sell : SharedOrderSide.Buy
                    }
                }));
            }, ct).ConfigureAwait(false);
        }

        #endregion
    }
}
