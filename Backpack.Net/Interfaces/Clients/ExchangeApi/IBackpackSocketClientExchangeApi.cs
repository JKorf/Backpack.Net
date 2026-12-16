using CryptoExchange.Net.Objects;
using System;
using System.Threading;
using System.Threading.Tasks;
using CryptoExchange.Net.Objects.Sockets;
using Backpack.Net.Objects.Models;
using CryptoExchange.Net.Interfaces.Clients;

namespace Backpack.Net.Interfaces.Clients.ExchangeApi
{
    /// <summary>
    /// Backpack Exchange streams
    /// </summary>
    public interface IBackpackSocketClientExchangeApi : ISocketApiClient<BackpackCredentials>, IDisposable
    {
        /// <summary>
        /// 
        /// <para><a href="XXX" /></para>
        /// </summary>
        /// <param name="onMessage">The event handler for the received data</param>
        /// <param name="ct">Cancellation token for closing this subscription</param>
        /// <returns>A stream subscription. This stream subscription can be used to be notified when the socket is disconnected/reconnected</returns>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToXXXUpdatesAsync(Action<DataEvent<BackpackModel>> onMessage, CancellationToken ct = default);

        /// <summary>
        /// [V2] Gets the aggregate Shared API interface. Shared APIs provide a common,
        /// exchange-independent contract for accessing functionality across different
        /// exchange client libraries.
        /// </summary>
        public IBackpackSocketClientExchangeSharedApi SharedApi { get; }
    }
}
