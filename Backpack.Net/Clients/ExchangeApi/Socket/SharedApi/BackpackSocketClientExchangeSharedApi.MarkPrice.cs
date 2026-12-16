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
        #region Subscribe To Mark Price Updates

        public SubscribeMarkPriceOptions SubscribeMarkPriceOptions { get; } = new SubscribeMarkPriceOptions(_exchangeName, false)
        {
            SupportsMultipleSymbols = true,
            MaxSymbolCount = BackpackSocketClientExchangeApi.MaxStreamsPerRequest
        };

        public async Task<WebSocketResult<UpdateSubscription>> SubscribeToMarkPriceUpdatesAsync(
            SubscribeMarkPriceRequest request, Action<DataEvent<SharedMarkPrice>> handler, CancellationToken ct = default)
        {
            var error = SubscribeMarkPriceOptions.ValidateRequest(request, this);
            if (error != null)
                return WebSocketResult.Fail<UpdateSubscription>(Exchange, error);

            var symbols = GetSymbols(request);
            return await _api.SubscribeToMarkPriceUpdatesAsync(symbols.Keys, update =>
            {
                var data = update.Data;
                symbols.TryGetValue(data.Symbol, out var symbol);
                handler(update.ToType(new SharedMarkPrice(symbol, data.Symbol, data.MarkPrice)));
            }, ct).ConfigureAwait(false);
        }

        #endregion

        #region Subscribe To Index Price Updates

        public SubscribeIndexPriceOptions SubscribeIndexPriceOptions { get; } = new SubscribeIndexPriceOptions(_exchangeName, false)
        {
            SupportsMultipleSymbols = true,
            MaxSymbolCount = BackpackSocketClientExchangeApi.MaxStreamsPerRequest
        };

        public async Task<WebSocketResult<UpdateSubscription>> SubscribeToIndexPriceUpdatesAsync(
            SubscribeIndexPriceRequest request, Action<DataEvent<SharedIndexPrice>> handler, CancellationToken ct = default)
        {
            var error = SubscribeIndexPriceOptions.ValidateRequest(request, this);
            if (error != null)
                return WebSocketResult.Fail<UpdateSubscription>(Exchange, error);

            var symbols = GetSymbols(request);
            return await _api.SubscribeToMarkPriceUpdatesAsync(symbols.Keys, update =>
            {
                var data = update.Data;
                symbols.TryGetValue(data.Symbol, out var symbol);
                if (data.IndexPrice.HasValue)
                    handler(update.ToType(new SharedIndexPrice(symbol, data.Symbol, data.IndexPrice.Value)));
            }, ct).ConfigureAwait(false);
        }

        #endregion

        #region Subscribe To Funding Info Updates

        public SubscribeFundingInfoOptions SubscribeFundingInfoOptions { get; } = new SubscribeFundingInfoOptions(_exchangeName, false)
        {
            SupportsMultipleSymbols = true,
            MaxSymbolCount = BackpackSocketClientExchangeApi.MaxStreamsPerRequest
        };

        public async Task<WebSocketResult<UpdateSubscription>> SubscribeToFundingInfoUpdatesAsync(
            SubscribeFundingInfoRequest request, Action<DataEvent<SharedFundingInfo>> handler, CancellationToken ct = default)
        {
            var error = SubscribeFundingInfoOptions.ValidateRequest(request, this);
            if (error != null)
                return WebSocketResult.Fail<UpdateSubscription>(Exchange, error);

            return await _api.SubscribeToMarkPriceUpdatesAsync(request.SymbolNames(FormatSymbol), update =>
            {
                var data = update.Data;
                if (data.FundingRate.HasValue)
                    handler(update.ToType(new SharedFundingInfo(data.FundingRate.Value, data.NextFundingTime, null)));
            }, ct).ConfigureAwait(false);
        }

        #endregion
    }
}
