using CryptoExchange.Net.SharedApis;
using Backpack.Net.Interfaces.Clients.ExchangeApi;

namespace Backpack.Net.Clients.ExchangeApi
{
    internal partial class BackpackSocketClientExchangeSharedApi :         
        SharedApiBase,
        IBackpackSocketClientExchangeSharedApi
    {
        private readonly BackpackSocketClientExchangeApi _api;

        private const string _topicId = "BackpackExchange";
        private const string _exchangeName = "Backpack";

        public override SharedClientInfo Discover() => SharedUtils.GetClientInfo(BackpackExchange.Metadata, this);

        public BackpackSocketClientExchangeSharedApi(BackpackSocketClientExchangeApi api)
            : base(
                  SharedTransport.Socket,
                  api,
#warning TODO
                  new[] { TradingMode.Spot, TradingMode.PerpetualLinear, TradingMode.PerpetualInverse, TradingMode.DeliveryLinear, TradingMode.DeliveryInverse },
                  () => api.Authenticated,
                  api.FormatSymbol)
        {
            _api = api;

            SetCapabilities();
        }
    }
}
