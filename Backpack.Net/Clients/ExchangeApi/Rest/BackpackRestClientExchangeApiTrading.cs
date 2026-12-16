using CryptoExchange.Net.Objects;
using Microsoft.Extensions.Logging;
using Backpack.Net.Interfaces.Clients.ExchangeApi;

namespace Backpack.Net.Clients.ExchangeApi
{
    /// <inheritdoc />
    internal class BackpackRestClientExchangeApiTrading : IBackpackRestClientExchangeApiTrading
    {
        private static readonly RequestDefinitionCache _definitions = new RequestDefinitionCache();
        private readonly BackpackRestClientExchangeApi _baseClient;
        private readonly ILogger _logger;

        internal BackpackRestClientExchangeApiTrading(ILogger logger, BackpackRestClientExchangeApi baseClient)
        {
            _baseClient = baseClient;
            _logger = logger;
        }
    }
}
