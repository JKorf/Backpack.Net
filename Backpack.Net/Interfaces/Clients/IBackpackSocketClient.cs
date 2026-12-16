using Backpack.Net.Interfaces.Clients.ExchangeApi;
using CryptoExchange.Net.Interfaces.Clients;

namespace Backpack.Net.Interfaces.Clients
{
    /// <summary>
    /// Client for accessing the Backpack websocket API
    /// </summary>
    public interface IBackpackSocketClient : ISocketClient<BackpackCredentials>
    {
        /// <summary>
        /// Exchange API endpoints
        /// </summary>
        /// <see cref="IBackpackSocketClientExchangeApi"/>
        public IBackpackSocketClientExchangeApi ExchangeApi { get; }


    }
}
