using Backpack.Net.Interfaces.Clients;
using Backpack.Net.Objects.Options;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Concurrent;
using System.Net.Http;
using CryptoExchange.Net.Clients;

namespace Backpack.Net.Clients
{
    /// <inheritdoc />
    public class BackpackUserClientProvider : UserClientProvider<
        IBackpackRestClient,
        IBackpackSocketClient,
        BackpackRestOptions,
        BackpackSocketOptions,
        BackpackCredentials,
        BackpackEnvironment
        >, IBackpackUserClientProvider
    {
        /// <inheritdoc />
        public override string ExchangeName => BackpackExchange.Metadata.Id;

        /// <summary>
        /// ctor
        /// </summary>
        /// <param name="optionsDelegate">Options to use for created clients</param>
        public BackpackUserClientProvider(Action<BackpackOptions>? optionsDelegate = null)
            : this(null, null, Options.Create(ApplyOptionsDelegate(optionsDelegate).Rest), Options.Create(ApplyOptionsDelegate(optionsDelegate).Socket))
        {
        }

        /// <summary>
        /// ctor
        /// </summary>
        public BackpackUserClientProvider(
            HttpClient? httpClient,
            ILoggerFactory? loggerFactory,
            IOptions<BackpackRestOptions> restOptions,
            IOptions<BackpackSocketOptions> socketOptions)
            : base(httpClient, loggerFactory, restOptions, socketOptions)
        {
        }

        /// <inheritdoc />
        protected override IBackpackRestClient ConstructRestClient(HttpClient client, ILoggerFactory? loggerFactory, IOptions<BackpackRestOptions> options)
            => new BackpackRestClient(client, loggerFactory, options);
        /// <inheritdoc />
        protected override IBackpackSocketClient ConstructSocketClient(ILoggerFactory? loggerFactory, IOptions<BackpackSocketOptions> options)
            => new BackpackSocketClient(options, loggerFactory);
    }
}
