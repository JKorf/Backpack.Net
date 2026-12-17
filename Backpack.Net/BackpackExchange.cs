using CryptoExchange.Net.Objects;
using CryptoExchange.Net.RateLimiting.Interfaces;
using CryptoExchange.Net.RateLimiting;
using System;
using CryptoExchange.Net.SharedApis;
using Backpack.Net.Converters;
using System.Text.Json;
using CryptoExchange.Net.Converters.SystemTextJson;
using CryptoExchange.Net.Converters;
using CryptoExchange.Net;
using CryptoExchange.Net.RateLimiting.Guards;
using CryptoExchange.Net.RateLimiting.Filters;

namespace Backpack.Net
{
    /// <summary>
    /// Backpack exchange information and configuration
    /// </summary>
    public static class BackpackExchange
    {
        internal static JsonSerializerOptions _serializerContext = SerializerOptions.WithConverters(JsonSerializerContextCache.GetOrCreate<BackpackSourceGenerationContext>());
        internal static readonly ParameterSerializationSettings _parameterSerializationSettings = CreateParameterSettings(BoolSerialization.String);
        internal static readonly ParameterSerializationSettings _bodyParameterSerializationSettings = CreateParameterSettings(BoolSerialization.Bool);

        // Query flags use lowercase strings, while JSON bodies require boolean values.
        private static ParameterSerializationSettings CreateParameterSettings(BoolSerialization boolSerialization)
            => new ParameterSerializationSettings
            {
                Decimal = DecimalSerialization.String,
                DateTimes = DateTimeSerialization.MillisecondsNumber,
                Bool = boolSerialization,
                Array = ArrayParametersSerialization.MultipleValues,
                SortComparer = StringComparer.Ordinal
            };

        /// <summary>
        /// Platform metadata
        /// </summary>
        public static PlatformInfo Metadata { get; } = new PlatformInfo(
                "Backpack",
                "Backpack",
                "https://raw.githubusercontent.com/JKorf/Backpack.Net/main/Backpack.Net/Icon/icon.png",
                "https://backpack.exchange",
                ["https://docs.backpack.exchange/#section/Introduction"],
                PlatformType.CryptoCurrencyExchange,
                CentralizationType.Centralized,
                BackpackEnvironment.All
                );

        /// <summary>
        /// Aliases for Backpack assets
        /// </summary>
        public static AssetAliasConfiguration AssetAliases { get; } = new AssetAliasConfiguration
        {
            Aliases = [
                new AssetAlias("USDC", SharedSymbol.UsdOrStable.ToUpperInvariant(), AliasType.OnlyToExchange)
            ]
        };

        /// <summary>
        /// Format a base and quote asset to an Backpack recognized symbol 
        /// </summary>
        /// <param name="baseAsset">Base asset</param>
        /// <param name="quoteAsset">Quote asset</param>
        /// <param name="tradingMode">Trading mode</param>
        /// <param name="deliverTime">Delivery time for delivery futures</param>
        /// <returns></returns>
        public static string FormatSymbol(string baseAsset, string quoteAsset, TradingMode tradingMode, DateTime? deliverTime = null)
        {
            baseAsset = AssetAliases.CommonToExchangeName(baseAsset.ToUpperInvariant());
            quoteAsset = AssetAliases.CommonToExchangeName(quoteAsset.ToUpperInvariant());

            if (tradingMode == TradingMode.Spot)
            return $"{baseAsset}_{quoteAsset}";

            return $"{baseAsset}_{quoteAsset}_PERP";
        }

        /// <summary>
        /// Rate limiter configuration for the Backpack API
        /// </summary>
        public static BackpackRateLimiters RateLimiter { get; } = new BackpackRateLimiters();
    }

    /// <summary>
    /// Rate limiter configuration for the Backpack API
    /// </summary>
    public class BackpackRateLimiters
    {
        /// <summary>
        /// Event for when a rate limit is triggered
        /// </summary>
        public event Action<RateLimitEvent> RateLimitTriggered;
        /// <summary>
        /// Event when the rate limit is updated. Note that it's only updated when a request is send, so there are no specific updates when the current usage is decaying.
        /// </summary>
        public event Action<RateLimitUpdateEvent> RateLimitUpdated;

#pragma warning disable CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider declaring as nullable.
        internal BackpackRateLimiters()
#pragma warning restore CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider declaring as nullable.
        {
            Initialize();
        }

        private void Initialize()
        {
            Backpack = new RateLimitGate("Backpack")
                .AddGuard(new RateLimitGuard(RateLimitGuard.PerApiKey, [], 1000, TimeSpan.FromMinutes(1), RateLimitWindowType.Sliding))
                .AddGuard(new RateLimitGuard(RateLimitGuard.PerHost, [], 2000, TimeSpan.FromMinutes(1), RateLimitWindowType.Sliding))
                .AddGuard(new RateLimitGuard(RateLimitGuard.PerHost, 
                    new ExactPathsFilter(["/wapi/v1/history/fills", "/wapi/v1/history/orders", "/api/v1/trades/history"]), 60, TimeSpan.FromMinutes(2), RateLimitWindowType.Sliding));
            Backpack.RateLimitTriggered += (x) => RateLimitTriggered?.Invoke(x);
            Backpack.RateLimitUpdated += (x) => RateLimitUpdated?.Invoke(x);
        }


        internal IRateLimitGate Backpack { get; private set; }

    }
}
