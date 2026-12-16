using CryptoExchange.Net.Attributes;
using CryptoExchange.Net.Converters.SystemTextJson;
using System.Text.Json.Serialization;

namespace Backpack.Net.Enums;

/// <summary>
/// Ticker interval
/// </summary>
[JsonConverter(typeof(EnumConverter<TickerInterval>))]
public enum TickerInterval
{
    /// <summary>
    /// ["<c>1d</c>"] One day
    /// </summary>
    [Map("1d")]
    OneDay,
    /// <summary>
    /// ["<c>1w</c>"] One week
    /// </summary>
    [Map("1w")]
    OneWeek,
}
