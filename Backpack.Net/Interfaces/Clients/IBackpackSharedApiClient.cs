using Backpack.Net.Interfaces.Clients.ExchangeApi;
using CryptoExchange.Net.SharedApis;

namespace Backpack.Net.Interfaces.Clients
{
    /// <summary>
    /// Client for the shared REST and WebSocket API implementations of Backpack
    /// </summary>
    public interface IBackpackSharedApiClient : ISharedApiClientBase
    {
        /// <summary>
        /// Shared REST operations
        /// </summary>
        IBackpackRestClientExchangeSharedApi Rest { get; }

        /// <summary>
        /// Shared WebSocket operations
        /// </summary>
        IBackpackSocketClientExchangeSharedApi Socket { get; }
    }
}
