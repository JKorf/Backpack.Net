using CryptoExchange.Net.SharedApis;
using Microsoft.Extensions.Options;
using Backpack.Net.Interfaces.Clients;
using Backpack.Net.Interfaces.Clients.ExchangeApi;
using Backpack.Net.Objects.Options;

namespace Backpack.Net.Clients
{
    /// <inheritdoc cref="IBackpackSharedApiClient" />
    public class BackpackSharedApiClient : SharedApiClientBase, IBackpackSharedApiClient
    {
        /// <inheritdoc />
        public IBackpackRestClientExchangeSharedApi Rest { get; }

        /// <inheritdoc />
        public IBackpackSocketClientExchangeSharedApi Socket { get; }

        /// <summary>
        /// ctor
        /// </summary>
        public BackpackSharedApiClient(
            IBackpackRestClient restClient,
            IBackpackSocketClient socketClient,
            IOptions<BackpackOptions> options)
            : base(options.Value.SharedApi.PreferredTransport, restClient.ExchangeApi.SharedApi, socketClient.ExchangeApi.SharedApi)
        {
            Rest = restClient.ExchangeApi.SharedApi;
            Socket = socketClient.ExchangeApi.SharedApi;
        }
    }
}
