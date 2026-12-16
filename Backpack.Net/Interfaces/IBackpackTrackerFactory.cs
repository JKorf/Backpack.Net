using CryptoExchange.Net.Interfaces;
using CryptoExchange.Net.SharedApis;
using CryptoExchange.Net.Trackers.UserData.Interfaces;
using CryptoExchange.Net.Trackers.UserData.Objects;

namespace Backpack.Net.Interfaces
{
    /// <summary>
    /// Tracker factory
    /// </summary>
    public interface IBackpackTrackerFactory : ITrackerFactory
    {
#warning TODO

        /// <summary>
        /// Create a new Spot user data tracker
        /// </summary>
        /// <param name="userIdentifier">User identifier</param>
        /// <param name="config">Configuration</param>
        /// <param name="credentials">Credentials</param>
        /// <param name="environment">Environment</param>
        /// <param name="exchangeParameters">Exchange specific parameters</param>
        IUserSpotDataTracker CreateUserSpotDataTracker(string userIdentifier, BackpackCredentials credentials, SpotUserDataTrackerConfig? config = null, BackpackEnvironment? environment = null, ExchangeParameters? exchangeParameters = null);
        /// <summary>
        /// Create a new spot user data tracker
        /// </summary>
        /// <param name="config">Configuration</param>
        /// <param name="exchangeParameters">Exchange specific parameters</param>
        IUserSpotDataTracker CreateUserSpotDataTracker(SpotUserDataTrackerConfig? config = null, ExchangeParameters? exchangeParameters = null);

        /// <summary>
        /// Create a new Futures user data tracker
        /// </summary>
        /// <param name="userIdentifier">User identifier</param>
        /// <param name="config">Configuration</param>
        /// <param name="credentials">Credentials</param>
        /// <param name="environment">Environment</param>
        /// <param name="exchangeParameters">Exchange specific parameters</param>
        IUserFuturesDataTracker CreateUserFuturesDataTracker(string userIdentifier, BackpackCredentials credentials, FuturesUserDataTrackerConfig? config = null, BackpackEnvironment? environment = null, ExchangeParameters? exchangeParameters = null);
        /// <summary>
        /// Create a new Futures user data tracker
        /// </summary>
        /// <param name="config">Configuration</param>
        /// <param name="exchangeParameters">Exchange specific parameters</param>
        IUserFuturesDataTracker CreateUserFuturesDataTracker(FuturesUserDataTrackerConfig? config = null, ExchangeParameters? exchangeParameters = null);
    }
}
