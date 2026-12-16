using CryptoExchange.Net.Attributes;
using CryptoExchange.Net.Converters.SystemTextJson;
using System.Text.Json.Serialization;

namespace Backpack.Net.Enums;

/// <summary>
/// Source of ticker and K-line data
/// </summary>
[JsonConverter(typeof(EnumConverter<MarketDataSource>))]
public enum MarketDataSource
{
    /// <summary>
    /// ["<c>Venue</c>"] Trades on Backpack
    /// </summary>
    [Map("Venue")]
    Venue,
    /// <summary>
    /// ["<c>External</c>"] External market data for tokenized stocks
    /// </summary>
    [Map("External")]
    External,
}
