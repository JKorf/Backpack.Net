using CryptoExchange.Net.Interfaces.Clients;
using System;

namespace Backpack.Net.Interfaces.Clients.ExchangeApi
{
    /// <summary>
    /// Backpack Exchange API endpoints
    /// </summary>
    public interface IBackpackRestClientExchangeApi : IRestApiClient<BackpackCredentials>, IDisposable
    {
        /// <summary>
        /// Endpoints related to account settings, info or actions
        /// </summary>
        /// <see cref="IBackpackRestClientExchangeApiAccount" />
        public IBackpackRestClientExchangeApiAccount Account { get; }

        /// <summary>
        /// Endpoints related to retrieving market and system data
        /// </summary>
        /// <see cref="IBackpackRestClientExchangeApiExchangeData" />
        public IBackpackRestClientExchangeApiExchangeData ExchangeData { get; }

        /// <summary>
        /// Endpoints related to orders and trades
        /// </summary>
        /// <see cref="IBackpackRestClientExchangeApiTrading" />
        public IBackpackRestClientExchangeApiTrading Trading { get; }

        /// <summary>
        /// [V2] Gets the aggregate Shared API interface. Shared APIs provide a common,
        /// exchange-independent contract for accessing functionality across different
        /// exchange client libraries.
        /// </summary>
        public IBackpackRestClientExchangeSharedApi SharedApi { get; }
    }
}
