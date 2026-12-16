using CryptoExchange.Net.Objects;
using Backpack.Net.Interfaces.Clients.ExchangeApi;

namespace Backpack.Net.Clients.ExchangeApi
{
    /// <inheritdoc />
    internal class BackpackRestClientExchangeApiAccount : IBackpackRestClientExchangeApiAccount
    {
        private static readonly RequestDefinitionCache _definitions = new RequestDefinitionCache();
        private readonly BackpackRestClientExchangeApi _baseClient;

        internal BackpackRestClientExchangeApiAccount(BackpackRestClientExchangeApi baseClient)
        {
            _baseClient = baseClient;
        }
    }
}
