using CryptoExchange.Net.Attributes;
using CryptoExchange.Net.Converters.SystemTextJson;
using System.Text.Json.Serialization;

namespace Backpack.Net.Enums;

/// <summary>
/// Orders to include in a bulk cancellation
/// </summary>
[JsonConverter(typeof(EnumConverter<CancelOrderType>))]
public enum CancelOrderType
{
    /// <summary>
    /// ["<c>RestingLimitOrder</c>"] Resting limit order
    /// </summary>
    [Map("RestingLimitOrder")]
    RestingLimitOrder,
    /// <summary>
    /// ["<c>ConditionalOrder</c>"] Conditional order
    /// </summary>
    [Map("ConditionalOrder")]
    ConditionalOrder,
}
