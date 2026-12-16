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
        #region Subscribe To Book Ticker Updates

        public SubscribeBookTickerOptions SubscribeBookTickerOptions { get; } = new SubscribeBookTickerOptions(_exchangeName, false)
        {
            SupportsMultipleSymbols = true,
            MaxSymbolCount = BackpackSocketClientExchangeApi.MaxStreamsPerRequest
        };

        public async Task<WebSocketResult<UpdateSubscription>> SubscribeToBookTickerUpdatesAsync(
            SubscribeBookTickerRequest request, Action<DataEvent<SharedBookTicker>> handler, CancellationToken ct = default)
        {
            var error = SubscribeBookTickerOptions.ValidateRequest(request, this);
            if (error != null)
                return WebSocketResult.Fail<UpdateSubscription>(Exchange, error);

            var symbols = GetSymbols(request);

            return await _api.SubscribeToBookTickerUpdatesAsync(symbols.Keys, update =>
            {
                var ticker = update.Data;
                symbols.TryGetValue(ticker.Symbol, out var symbol);
                handler(update.ToType(new SharedBookTicker(symbol, ticker.Symbol,
                    ticker.BestAskPrice ?? 0, new SharedOrderQuantity(ticker.BestAskQuantity),
                    ticker.BestBidPrice ?? 0, new SharedOrderQuantity(ticker.BestBidQuantity))));
            }, ct).ConfigureAwait(false);
        }

        #endregion
    }
}
