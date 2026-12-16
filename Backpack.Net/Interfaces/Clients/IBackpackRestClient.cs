using Backpack.Net.Interfaces.Clients.ExchangeApi;
using CryptoExchange.Net.Interfaces.Clients;

namespace Backpack.Net.Interfaces.Clients
{
    /// <summary>
    /// Client for accessing the Backpack Rest API. 
    /// </summary>
    public interface IBackpackRestClient : IRestClient<BackpackCredentials>
    {
        /// <summary>
        /// Exchange API endpoints
        /// </summary>
        /// <see cref="IBackpackRestClientExchangeApi"/>
        public IBackpackRestClientExchangeApi ExchangeApi { get; }

    }
}
