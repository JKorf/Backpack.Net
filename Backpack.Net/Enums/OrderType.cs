using CryptoExchange.Net.Attributes;
using CryptoExchange.Net.Converters.SystemTextJson;
using System.Text.Json.Serialization;

namespace Backpack.Net.Enums;

/// <summary>
/// Order type
/// </summary>
[JsonConverter(typeof(EnumConverter<OrderType>))]
public enum OrderType
{
    /// <summary>
    /// ["<c>Market</c>"] Market
    /// </summary>
    [Map("Market", "MARKET")]
    Market,
    /// <summary>
    /// ["<c>Limit</c>"] Limit
    /// </summary>
    [Map("Limit", "LIMIT")]
    Limit,
}
