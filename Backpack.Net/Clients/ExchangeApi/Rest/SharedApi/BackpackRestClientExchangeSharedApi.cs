using CryptoExchange.Net.SharedApis;
using Backpack.Net.Interfaces.Clients.ExchangeApi;

namespace Backpack.Net.Clients.ExchangeApi
{
    internal partial class BackpackRestClientExchangeSharedApi :
        SharedApiBase,
        IBackpackRestClientExchangeSharedApi
    {
        private readonly BackpackRestClientExchangeApi _api;

        private const string _topicId = "BackpackExchange";
        private const string _exchangeName = "Backpack";

        public override SharedClientInfo Discover() => SharedUtils.GetClientInfo(BackpackExchange.Metadata, this);

        public BackpackRestClientExchangeSharedApi(BackpackRestClientExchangeApi api)
            : base(
                  SharedTransport.Rest,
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
