using CryptoExchange.Net.Attributes;
using CryptoExchange.Net.Converters.SystemTextJson;
using System.Text.Json.Serialization;

namespace Backpack.Net.Enums;

/// <summary>
/// Unit of slippage tolerance
/// </summary>
[JsonConverter(typeof(EnumConverter<SlippageToleranceType>))]
public enum SlippageToleranceType
{
    /// <summary>
    /// ["<c>TickSize</c>"] Number of price ticks
    /// </summary>
    [Map("TickSize")]
    Ticks,
    /// <summary>
    /// ["<c>Percent</c>"] Percent
    /// </summary>
    [Map("Percent")]
    Percent,
}
