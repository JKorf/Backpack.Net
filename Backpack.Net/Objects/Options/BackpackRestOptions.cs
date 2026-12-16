using CryptoExchange.Net.Objects.Options;

namespace Backpack.Net.Objects.Options
{
    /// <summary>
    /// Options for the BackpackRestClient
    /// </summary>
    public class BackpackRestOptions : RestExchangeOptions<BackpackEnvironment, BackpackCredentials>
    {
        /// <summary>
        /// Default options for new clients
        /// </summary>
        internal static BackpackRestOptions Default { get; set; } = new BackpackRestOptions()
        {
            Environment = BackpackEnvironment.Live,
            AutoTimestamp = true
        };

        /// <summary>
        /// ctor
        /// </summary>
        public BackpackRestOptions()
        {
            Default?.Set(this);
        }

        /// <summary>
        /// Exchange API options
        /// </summary>
        public RestApiOptions ExchangeOptions { get; private set; } = new RestApiOptions();

        /// <summary>
        /// Broker id
        /// </summary>
        public string? BrokerId { get; set; }

        internal BackpackRestOptions Set(BackpackRestOptions targetOptions)
        {
            targetOptions = base.Set<BackpackRestOptions>(targetOptions);
            targetOptions.BrokerId = BrokerId;
            targetOptions.ExchangeOptions = ExchangeOptions.Set(targetOptions.ExchangeOptions);
            return targetOptions;
        }
    }
}
