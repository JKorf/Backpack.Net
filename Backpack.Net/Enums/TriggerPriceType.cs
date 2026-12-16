using CryptoExchange.Net.Attributes;
using CryptoExchange.Net.Converters.SystemTextJson;
using System.Text.Json.Serialization;

namespace Backpack.Net.Enums;

/// <summary>
/// Reference price for a conditional order
/// </summary>
[JsonConverter(typeof(EnumConverter<TriggerPriceType>))]
public enum TriggerPriceType
{
    /// <summary>
    /// ["<c>MarkPrice</c>"] Mark price
    /// </summary>
    [Map("MarkPrice")]
    MarkPrice,
    /// <summary>
    /// ["<c>LastPrice</c>"] Last price
    /// </summary>
    [Map("LastPrice")]
    LastPrice,
    /// <summary>
    /// ["<c>IndexPrice</c>"] Index price
    /// </summary>
    [Map("IndexPrice")]
    IndexPrice,
}
