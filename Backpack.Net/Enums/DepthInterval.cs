using CryptoExchange.Net.Attributes;
using CryptoExchange.Net.Converters.SystemTextJson;
using System.Text.Json.Serialization;

namespace Backpack.Net.Enums;

/// <summary>
/// Aggregation interval for incremental order book updates
/// </summary>
[JsonConverter(typeof(EnumConverter<DepthInterval>))]
public enum DepthInterval
{
    /// <summary>
    /// ["<c>200ms</c>"] 200 milliseconds
    /// </summary>
    [Map("200ms")]
    TwoHundredMilliseconds,
    /// <summary>
    /// ["<c>600ms</c>"] 600 milliseconds
    /// </summary>
    [Map("600ms")]
    SixHundredMilliseconds,
    /// <summary>
    /// ["<c>1000ms</c>"] 1000 milliseconds
    /// </summary>
    [Map("1000ms")]
    OneSecond
}
