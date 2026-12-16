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
        #region Subscribe To Incremental Order Book Updates

        public SubscribeIncrementalOrderBookOptions SubscribeIncrementalOrderBookOptions { get; } = new SubscribeIncrementalOrderBookOptions(_exchangeName, false, [], true, SharedOrderBookSubscriptionType.OnlyIncremental)
        {
            SupportsMultipleSymbols = true,
            MaxSymbolCount = BackpackSocketClientExchangeApi.MaxStreamsPerRequest
        };

        public async Task<WebSocketResult<UpdateSubscription>> SubscribeToIncrementalOrderBookUpdatesAsync(
            SubscribeOrderBookRequest request, Action<DataEvent<SharedIncrementalOrderBook>> handler, CancellationToken ct = default)
        {
            var error = SubscribeIncrementalOrderBookOptions.ValidateRequest(request, this);
            if (error != null)
                return WebSocketResult.Fail<UpdateSubscription>(Exchange, error);

            return await _api.SubscribeToOrderBookUpdatesAsync(request.SymbolNames(FormatSymbol), update =>
            {
                var data = update.Data;
                handler(update.ToType(new SharedIncrementalOrderBook(SharedQuantityType.BaseAsset,
                    data.FirstUpdateId, data.LastUpdateId, data.Asks, data.Bids)));
            }, ct: ct).ConfigureAwait(false);
        }

        #endregion
    }
}
