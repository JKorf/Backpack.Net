using CryptoExchange.Net.SharedApis;
using Backpack.Net.Interfaces.Clients.ExchangeApi;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace Backpack.Net.Clients.ExchangeApi
{
    internal partial class BackpackSocketClientExchangeSharedApi :         
        SharedApiBase,
        IBackpackSocketClientExchangeSharedApi
    {
        private readonly BackpackSocketClientExchangeApi _api;

        private const string _exchangeName = "Backpack";

        public override SharedClientInfo Discover() => SharedUtils.GetClientInfo(BackpackExchange.Metadata, this);

        public Task UnsubscribeAllAsync() => _api.UnsubscribeAllAsync();

        public BackpackSocketClientExchangeSharedApi(BackpackSocketClientExchangeApi api)
            : base(
                  SharedTransport.Socket,
                  api,
                  new[] { TradingMode.Spot, TradingMode.PerpetualLinear },
                  () => api.Authenticated,
                  api.FormatSymbol)
        {
            _api = api;

            SetCapabilities(SubscribeBookTickerOptions, SubscribeIncrementalOrderBookOptions, SubscribeKlineOptions,
                SubscribeTickerOptions, SubscribeTradeOptions, SubscribeMarkPriceOptions, SubscribeIndexPriceOptions,
                SubscribeFundingInfoOptions, SubscribeBalanceOptions, SubscribePositionOptions,
                SubscribeSpotOrderOptions, SubscribeFuturesOrderOptions);
        }

        private Dictionary<string, SharedSymbol> GetSymbols(SharedSymbolRequest request)
        {
            var symbols = new Dictionary<string, SharedSymbol>();
            foreach (var symbol in request.Symbols ?? [request.Symbol!])
                symbols[symbol.GetSymbol(FormatSymbol)] = symbol;
            return symbols;
        }
    }
}
