using CryptoExchange.Net.Objects.Options;
using System;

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

        /// <summary>
        /// Optional broker key sent when placing a single order
        /// </summary>
        public string? BrokerKey { get; set; }

        private TimeSpan _receiveWindow = TimeSpan.FromSeconds(5);

        /// <summary>
        /// Validity period for signed REST requests, sent as X-Window in whole milliseconds.
        /// Defaults to 5 seconds. The maximum is 10 minutes.
        /// </summary>
        public TimeSpan ReceiveWindow
        {
            get => _receiveWindow;
            set
            {
                if (value <= TimeSpan.Zero || value > TimeSpan.FromMinutes(10) || value.Ticks % TimeSpan.TicksPerMillisecond != 0)
                    throw new ArgumentOutOfRangeException(nameof(ReceiveWindow), "Use a whole number of milliseconds from 1 to 600000.");

                _receiveWindow = value;
            }
        }

        internal BackpackRestOptions Set(BackpackRestOptions targetOptions)
        {
            targetOptions = base.Set<BackpackRestOptions>(targetOptions);
            targetOptions.BrokerId = BrokerId;
            targetOptions.BrokerKey = BrokerKey;
            targetOptions.ReceiveWindow = ReceiveWindow;
            targetOptions.ExchangeOptions = ExchangeOptions.Set(targetOptions.ExchangeOptions);
            return targetOptions;
        }
    }
}
