using CryptoExchange.Net;
using CryptoExchange.Net.Clients;
using CryptoExchange.Net.Interfaces;
using CryptoExchange.Net.Interfaces.Clients;
using CryptoExchange.Net.SharedApis;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System;
using System.Net.Http;
using System.Threading;
using Backpack.Net;
using Backpack.Net.Clients;
using Backpack.Net.Interfaces;
using Backpack.Net.Interfaces.Clients;
using Backpack.Net.Objects.Options;
using Backpack.Net.SymbolOrderBooks;
using CryptoExchange.Net.OrderBook.V2.Interfaces;

namespace Microsoft.Extensions.DependencyInjection
{
    /// <summary>
    /// Extensions for DI
    /// </summary>
    public static class ServiceCollectionExtensions
    {

        /// <summary>
        /// Add services such as the IBackpackRestClient and IBackpackSocketClient. Configures the services based on the provided configuration.
        /// </summary>
        /// <param name="services">The service collection</param>
        /// <param name="configuration">The configuration(section) containing the options</param>
        /// <returns></returns>
        public static IServiceCollection AddBackpack(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            var options = BackpackOptions.CreateFromConfiguration(configuration);

            services.AddSingleton(Options.Options.Create(options.Rest));
            services.AddSingleton(Options.Options.Create(options.Socket));
            services.AddSingleton(Options.Options.Create(options));

            return AddBackpackCore(services, options.SocketClientLifeTime);
        }

        /// <summary>
        /// Add services such as the IBackpackRestClient and IBackpackSocketClient. Services will be configured based on the provided options.
        /// </summary>
        /// <param name="services">The service collection</param>
        /// <param name="optionsDelegate">Set options for the Backpack services</param>
        /// <returns></returns>
        public static IServiceCollection AddBackpack(
            this IServiceCollection services,
            Action<BackpackOptions>? optionsDelegate = null)
        {
            var options = BackpackOptions.Create(optionsDelegate);

            services.AddSingleton(Options.Options.Create(options.Rest));
            services.AddSingleton(Options.Options.Create(options.Socket));
            services.AddSingleton(Options.Options.Create(options));

            return AddBackpackCore(services, options.SocketClientLifeTime);
        }

        private static IServiceCollection AddBackpackCore(
            this IServiceCollection services,
            ServiceLifetime? socketClientLifeTime = null)
        {
            services.AddHttpClient<IBackpackRestClient, BackpackRestClient>((client, serviceProvider) =>
            {
                var options = serviceProvider.GetRequiredService<IOptions<BackpackRestOptions>>().Value;
                client.Timeout = options.RequestTimeout;
                return new BackpackRestClient(client, serviceProvider.GetRequiredService<ILoggerFactory>(), serviceProvider.GetRequiredService<IOptions<BackpackRestOptions>>());
            }).ConfigurePrimaryHttpMessageHandler((serviceProvider) => {
                var options = serviceProvider.GetRequiredService<IOptions<BackpackRestOptions>>().Value;
                return LibraryHelpers.CreateHttpClientMessageHandler(options);
            }).SetHandlerLifetime(Timeout.InfiniteTimeSpan);
            services.Add(new ServiceDescriptor(typeof(IBackpackSocketClient), x => { return new BackpackSocketClient(x.GetRequiredService<IOptions<BackpackSocketOptions>>(), x.GetRequiredService<ILoggerFactory>()); }, socketClientLifeTime ?? ServiceLifetime.Singleton));

            services.AddTransient<IClientOrderBookFactory, BackpackClientOrderBookFactory>();
            services.AddTransient<ITrackerFactory, BackpackTrackerFactory>();
            services.AddTransient<IBackpackTrackerFactory, BackpackTrackerFactory>();
            services.AddSingleton<IBackpackUserClientProvider, BackpackUserClientProvider>(x =>
                new BackpackUserClientProvider(
                    x.GetRequiredService<IHttpClientFactory>().CreateClient(typeof(IBackpackRestClient).Name),
                    x.GetRequiredService<ILoggerFactory>(),
                    x.GetRequiredService<IOptions<BackpackRestOptions>>(),
                    x.GetRequiredService<IOptions<BackpackSocketOptions>>()));

            services.RegisterSharedApiClient<
                IBackpackSharedApiClient,
                BackpackSharedApiClient>(sharedApis => { }
#warning TODO
                    //sharedApis
                    //.Add(client => client.SpotRest)
                    //.Add(client => client.SpotSocket)
                    );

            return services;
        }
    }
}
