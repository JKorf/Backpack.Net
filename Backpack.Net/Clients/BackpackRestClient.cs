using Microsoft.Extensions.Logging;
using System.Net.Http;
using System;
using Backpack.Net.Interfaces.Clients;
using Backpack.Net.Objects.Options;
using CryptoExchange.Net.Clients;
using Microsoft.Extensions.Options;
using Backpack.Net.Interfaces.Clients.ExchangeApi;
using Backpack.Net.Clients.ExchangeApi;

namespace Backpack.Net.Clients
{
    /// <inheritdoc cref="IBackpackRestClient" />
    public class BackpackRestClient : BaseRestClient<BackpackEnvironment, BackpackCredentials>, IBackpackRestClient
    {
        #region Api clients

        /// <inheritdoc />
        public IBackpackRestClientExchangeApi ExchangeApi { get; }


        #endregion

        #region constructor/destructor

        /// <summary>
        /// Create a new instance of the BackpackRestClient using provided options
        /// </summary>
        /// <param name="optionsDelegate">Option configuration delegate</param>
        public BackpackRestClient(Action<BackpackRestOptions>? optionsDelegate = null)
            : this(null, null, Options.Create(ApplyOptionsDelegate(optionsDelegate)))
        {
        }

        /// <summary>
        /// Create a new instance of the BackpackRestClient using provided options
        /// </summary>
        /// <param name="options">Option configuration</param>
        /// <param name="loggerFactory">The logger factory</param>
        /// <param name="httpClient">Http client for this client</param>
        public BackpackRestClient(HttpClient? httpClient, ILoggerFactory? loggerFactory, IOptions<BackpackRestOptions> options) : base(loggerFactory, "Backpack")
        {
            Initialize(options.Value);

            ExchangeApi = AddApiClient(new BackpackRestClientExchangeApi(loggerFactory, httpClient, options.Value));
        }

        #endregion

        /// <summary>
        /// Set the default options to be used when creating new clients
        /// </summary>
        /// <param name="optionsDelegate">Option configuration delegate</param>
        public static void SetDefaultOptions(Action<BackpackRestOptions> optionsDelegate)
        {
            BackpackRestOptions.Default = ApplyOptionsDelegate(optionsDelegate);
        }
    }
}
