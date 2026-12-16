using CryptoExchange.Net.Clients;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System;
using Backpack.Net.Interfaces.Clients;
using Backpack.Net.Objects.Options;
using Backpack.Net.Clients.ExchangeApi;
using Backpack.Net.Interfaces.Clients.ExchangeApi;

namespace Backpack.Net.Clients
{
    /// <inheritdoc cref="IBackpackSocketClient" />
    public class BackpackSocketClient : BaseSocketClient<BackpackEnvironment, BackpackCredentials>, IBackpackSocketClient
    {
        #region fields
        #endregion

        #region Api clients

        /// <inheritdoc />
        public IBackpackSocketClientExchangeApi ExchangeApi { get; }


        #endregion

        #region constructor/destructor

        /// <summary>
        /// Create a new instance of BackpackSocketClient
        /// </summary>
        /// <param name="optionsDelegate">Option configuration delegate</param>
        public BackpackSocketClient(Action<BackpackSocketOptions>? optionsDelegate = null)
            : this(Options.Create(ApplyOptionsDelegate(optionsDelegate)), null)
        {
        }

        /// <summary>
        /// Create a new instance of BackpackSocketClient
        /// </summary>
        /// <param name="loggerFactory">The logger factory</param>
        /// <param name="options">Option configuration</param>
        public BackpackSocketClient(IOptions<BackpackSocketOptions> options, ILoggerFactory? loggerFactory = null) : base(loggerFactory, "Backpack")
        {
            Initialize(options.Value);

            ExchangeApi = AddApiClient(new BackpackSocketClientExchangeApi(loggerFactory, options.Value));
        }
        #endregion

        /// <summary>
        /// Set the default options to be used when creating new clients
        /// </summary>
        /// <param name="optionsDelegate">Option configuration delegate</param>
        public static void SetDefaultOptions(Action<BackpackSocketOptions> optionsDelegate)
        {
            BackpackSocketOptions.Default = ApplyOptionsDelegate(optionsDelegate);
        }
    }
}
