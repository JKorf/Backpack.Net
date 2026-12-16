using CryptoExchange.Net.Objects.Options;

namespace Backpack.Net.Objects.Options
{
    /// <summary>
    /// Options for the BackpackSocketClient
    /// </summary>
    public class BackpackSocketOptions : SocketExchangeOptions<BackpackEnvironment, BackpackCredentials>
    {
        /// <summary>
        /// Default options for new clients
        /// </summary>
        internal static BackpackSocketOptions Default { get; set; } = new BackpackSocketOptions()
        {
            Environment = BackpackEnvironment.Live,
            SocketSubscriptionsCombineTarget = 10
        };

        /// <summary>
        /// ctor
        /// </summary>
        public BackpackSocketOptions()
        {
            Default?.Set(this);
        }

        /// <summary>
        /// Exchange API options
        /// </summary>
        public SocketApiOptions ExchangeOptions { get; private set; } = new SocketApiOptions();

        internal BackpackSocketOptions Set(BackpackSocketOptions targetOptions)
        {
            targetOptions = base.Set<BackpackSocketOptions>(targetOptions);
            targetOptions.ExchangeOptions = ExchangeOptions.Set(targetOptions.ExchangeOptions);

            return targetOptions;
        }
    }
}
