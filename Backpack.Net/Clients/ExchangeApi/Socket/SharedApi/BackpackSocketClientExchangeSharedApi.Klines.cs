using Backpack.Net.Enums;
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
        #region Subscribe To Kline Updates

        public SubscribeKlineOptions SubscribeKlineOptions { get; } = new SubscribeKlineOptions(_exchangeName, false)
        {
            SupportsMultipleSymbols = true,
            MaxSymbolCount = BackpackSocketClientExchangeApi.MaxStreamsPerRequest,
            RequestNotes = "Candles without trades are omitted because they have no prices."
        };

        public async Task<WebSocketResult<UpdateSubscription>> SubscribeToKlineUpdatesAsync(
            SubscribeKlineRequest request, Action<DataEvent<SharedKline>> handler, CancellationToken ct = default)
        {
            var error = SubscribeKlineOptions.ValidateRequest(request, this);
            if (error != null)
                return WebSocketResult.Fail<UpdateSubscription>(Exchange, error);

            var interval = (KlineInterval)Enum.Parse(typeof(KlineInterval), request.Interval.ToString());
            var symbols = GetSymbols(request);
            return await _api.SubscribeToKlineUpdatesAsync(symbols.Keys, interval, update =>
            {
                var data = update.Data;
                symbols.TryGetValue(data.Symbol, out var symbol);
                // SharedKline requires all four prices. A candle without trades has none.
                if (data.OpenPrice == null || data.HighPrice == null || data.LowPrice == null || data.ClosePrice == null)
                    return;

                handler(update.ToType(new SharedKline(symbol, data.Symbol, data.OpenTime, data.ClosePrice.Value,
                    data.HighPrice.Value, data.LowPrice.Value, data.OpenPrice.Value, new SharedOrderQuantity(data.Volume))));
            }, ct).ConfigureAwait(false);
        }

        #endregion
    }
}
