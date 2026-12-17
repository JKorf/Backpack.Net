using CryptoExchange.Net.SharedApis;
using CryptoExchange.Net.Trackers.UserData;
using CryptoExchange.Net.Trackers.UserData.Objects;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Backpack.Net.Interfaces.Clients;

namespace Backpack.Net
{
    /// <inheritdoc />
    public class BackpackUserSpotDataTracker : UserSpotDataTracker
    {
        /// <summary>
        /// ctor
        /// </summary>
        public BackpackUserSpotDataTracker(
            ILogger<BackpackUserSpotDataTracker> logger,
            IBackpackRestClient restClient,
            IBackpackSocketClient socketClient,
            string? userIdentifier,
            SpotUserDataTrackerConfig? config = null,
            ExchangeParameters? exchangeParameters = null) : base(
                logger,
                restClient.ExchangeApi.SharedApi,
                restClient.ExchangeApi.SharedApi,
                socketClient.ExchangeApi.SharedApi,
                restClient.ExchangeApi.SharedApi,
                restClient.ExchangeApi.SharedApi,
                socketClient.ExchangeApi.SharedApi,
                restClient.ExchangeApi.SharedApi,
                null,
                userIdentifier,
                config ?? new SpotUserDataTrackerConfig(),
                exchangeParameters)
        {

        }
    }

    /// <inheritdoc />
    public class BackpackUserFuturesDataTracker : UserFuturesDataTracker
    {
        /// <inheritdoc />
        protected override bool WebsocketPositionUpdatesAreFullSnapshots => false;

        /// <summary>
        /// ctor
        /// </summary>
        public BackpackUserFuturesDataTracker(
            ILogger<BackpackUserFuturesDataTracker> logger,
            IBackpackRestClient restClient,
            IBackpackSocketClient socketClient,
            string? userIdentifier,
            FuturesUserDataTrackerConfig? config = null,
            ExchangeParameters? exchangeParameters = null) :
            base(logger,
                restClient.ExchangeApi.SharedApi,
                restClient.ExchangeApi.SharedApi,
                socketClient.ExchangeApi.SharedApi,
                restClient.ExchangeApi.SharedApi,
                restClient.ExchangeApi.SharedApi,
                socketClient.ExchangeApi.SharedApi,
                restClient.ExchangeApi.SharedApi,
                null,
                restClient.ExchangeApi.SharedApi,
                socketClient.ExchangeApi.SharedApi,
                userIdentifier,
                config ?? new FuturesUserDataTrackerConfig(),
                null,
                exchangeParameters)
        {

        }
    }
}
