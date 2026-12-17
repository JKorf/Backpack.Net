using CryptoExchange.Net.Authentication;
using CryptoExchange.Net.SharedApis;
using CryptoExchange.Net.Trackers.Klines;
using CryptoExchange.Net.Trackers.Trades;
using CryptoExchange.Net.Trackers.UserData.Interfaces;
using CryptoExchange.Net.Trackers.UserData.Objects;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using System;
using Backpack.Net.Clients;
using Backpack.Net.Interfaces;
using Backpack.Net.Interfaces.Clients;

namespace Backpack.Net
{
    /// <inheritdoc />
    public class BackpackTrackerFactory : IBackpackTrackerFactory
    {
        private readonly IServiceProvider? _serviceProvider;

        /// <summary>
        /// ctor
        /// </summary>
        public BackpackTrackerFactory()
        {
        }

        /// <summary>
        /// ctor
        /// </summary>
        /// <param name="serviceProvider">Service provider for resolving logging and clients</param>
        public BackpackTrackerFactory(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        /// <inheritdoc />
        public bool CanCreateKlineTracker(SharedSymbol symbol, SharedKlineInterval interval)
        {
            var client = _serviceProvider?.GetRequiredService<IBackpackSocketClient>() ?? new BackpackSocketClient();
            var klineOptions = client.ExchangeApi.SharedApi.SubscribeKlineOptions;
            return klineOptions.IsSupported(interval); 
        }

        /// <inheritdoc />
        public bool CanCreateTradeTracker(SharedSymbol symbol) => true;

        /// <inheritdoc />
        public IKlineTracker CreateKlineTracker(SharedSymbol symbol, SharedKlineInterval interval, int? limit = null, TimeSpan? period = null, ExchangeParameters? exchangeParameters = null)
        {
            var restClient = _serviceProvider?.GetRequiredService<IBackpackRestClient>() ?? new BackpackRestClient();
            var socketClient = _serviceProvider?.GetRequiredService<IBackpackSocketClient>() ?? new BackpackSocketClient();

            return new KlineTracker(
                _serviceProvider?.GetRequiredService<ILoggerFactory>().CreateLogger(restClient.Exchange),
                restClient.ExchangeApi.SharedApi,
                socketClient.ExchangeApi.SharedApi,
                symbol,
                interval,
                limit,
                period,
                exchangeParameters
                );
        }

        /// <inheritdoc />
        public ITradeTracker CreateTradeTracker(SharedSymbol symbol, int? limit = null, TimeSpan? period = null, ExchangeParameters? exchangeParameters = null)
        {
            var restClient = _serviceProvider?.GetRequiredService<IBackpackRestClient>() ?? new BackpackRestClient();
            var socketClient = _serviceProvider?.GetRequiredService<IBackpackSocketClient>() ?? new BackpackSocketClient();

            return new TradeTracker(
                _serviceProvider?.GetRequiredService<ILoggerFactory>().CreateLogger(restClient.Exchange),
                restClient.ExchangeApi.SharedApi,
                restClient.ExchangeApi.SharedApi,
                socketClient.ExchangeApi.SharedApi,
                symbol,
                limit,
                period,
                TradeQuantityType.BaseAsset,
                exchangeParameters
                );
        }

        /// <inheritdoc />
        public IUserSpotDataTracker CreateUserSpotDataTracker(SpotUserDataTrackerConfig? config = null, ExchangeParameters? exchangeParameters = null)
        {
            var restClient = _serviceProvider?.GetRequiredService<IBackpackRestClient>() ?? new BackpackRestClient();
            var socketClient = _serviceProvider?.GetRequiredService<IBackpackSocketClient>() ?? new BackpackSocketClient();
            return new BackpackUserSpotDataTracker(
                _serviceProvider?.GetRequiredService<ILogger<BackpackUserSpotDataTracker>>() ?? new NullLogger<BackpackUserSpotDataTracker>(),
                restClient,
                socketClient,
                null,
                config,
                exchangeParameters
                );
        }

        /// <inheritdoc />
        public IUserSpotDataTracker CreateUserSpotDataTracker(string userIdentifier, BackpackCredentials credentials, SpotUserDataTrackerConfig? config = null, BackpackEnvironment? environment = null, ExchangeParameters? exchangeParameters = null)
        {
            var clientProvider = _serviceProvider?.GetRequiredService<IBackpackUserClientProvider>() ?? new BackpackUserClientProvider();
            var restClient = clientProvider.GetRestClient(userIdentifier, credentials, environment);
            var socketClient = clientProvider.GetSocketClient(userIdentifier, credentials, environment);
            return new BackpackUserSpotDataTracker(
                _serviceProvider?.GetRequiredService<ILogger<BackpackUserSpotDataTracker>>() ?? new NullLogger<BackpackUserSpotDataTracker>(),
                restClient,
                socketClient,
                userIdentifier,
                config,
                exchangeParameters
                );
        }

        /// <inheritdoc />
        public IUserFuturesDataTracker CreateUserFuturesDataTracker(FuturesUserDataTrackerConfig? config = null, ExchangeParameters? exchangeParameters = null)
        {
            var restClient = _serviceProvider?.GetRequiredService<IBackpackRestClient>() ?? new BackpackRestClient();
            var socketClient = _serviceProvider?.GetRequiredService<IBackpackSocketClient>() ?? new BackpackSocketClient();
            return new BackpackUserFuturesDataTracker(
                _serviceProvider?.GetRequiredService<ILogger<BackpackUserFuturesDataTracker>>() ?? new NullLogger<BackpackUserFuturesDataTracker>(),
                restClient,
                socketClient,
                null,
                config,
                exchangeParameters
                );
        }

        /// <inheritdoc />
        public IUserFuturesDataTracker CreateUserFuturesDataTracker(string userIdentifier, BackpackCredentials credentials, FuturesUserDataTrackerConfig? config = null, BackpackEnvironment? environment = null, ExchangeParameters? exchangeParameters = null)
        {
            var clientProvider = _serviceProvider?.GetRequiredService<IBackpackUserClientProvider>() ?? new BackpackUserClientProvider();
            var restClient = clientProvider.GetRestClient(userIdentifier, credentials, environment);
            var socketClient = clientProvider.GetSocketClient(userIdentifier, credentials, environment);
            return new BackpackUserFuturesDataTracker(
                _serviceProvider?.GetRequiredService<ILogger<BackpackUserFuturesDataTracker>>() ?? new NullLogger<BackpackUserFuturesDataTracker>(),
                restClient,
                socketClient,
                userIdentifier,
                config,
                exchangeParameters
                );
        }
    }
}
