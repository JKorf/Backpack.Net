using CryptoExchange.Net.Clients;
using CryptoExchange.Net.SharedApis;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System;
using Backpack.Net.Interfaces.Clients;
using Backpack.Net.Objects.Options;

namespace Backpack.Net.Clients
{
    /// <inheritdoc cref="IBackpackSharedApiClient" />
    public class BackpackSharedApiClient : SharedApiClientBase, IBackpackSharedApiClient
    {
        /// <summary>
        /// ctor
        /// </summary>
        public BackpackSharedApiClient(
            IBackpackRestClient restClient,
            IBackpackSocketClient socketClient,
            IOptions<BackpackOptions> options)
            : base(options.Value.SharedApi.PreferredTransport
                #warning TODO

                )
        {
#warning TODO
        }
    }
}
