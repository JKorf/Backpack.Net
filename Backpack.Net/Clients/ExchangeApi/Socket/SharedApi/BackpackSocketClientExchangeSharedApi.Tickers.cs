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
        #region Subscribe To Ticker Updates

        public SubscribeTickerOptions SubscribeTickerOptions { get; } = new SubscribeTickerOptions(_exchangeName)
        {
            SupportsMultipleSymbols = true,
            MaxSymbolCount = BackpackSocketClientExchangeApi.MaxStreamsPerRequest
        };

        public async Task<WebSocketResult<UpdateSubscription>> SubscribeToTickerUpdatesAsync(
            SubscribeTickerRequest request, Action<DataEvent<SharedTicker>> handler, CancellationToken ct = default)
        {
            var error = SubscribeTickerOptions.ValidateRequest(request, this);
            if (error != null)
                return WebSocketResult.Fail<UpdateSubscription>(Exchange, error);

            var symbols = GetSymbols(request);
            return await _api.SubscribeToTickerUpdatesAsync(symbols.Keys, update =>
            {
                var data = update.Data;
                symbols.TryGetValue(data.Symbol, out var symbol);
                var change = data.FirstPrice > 0 ? (data.LastPrice - data.FirstPrice) / data.FirstPrice * 100 : null;
                handler(update.ToType(new SharedTicker(symbol, data.Symbol, data.LastPrice, data.HighPrice, data.LowPrice,
                    new SharedOrderQuantity(data.Volume, data.QuoteVolume), change)));
            }, ct).ConfigureAwait(false);
        }

        #endregion
    }
}
