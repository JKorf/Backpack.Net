using CryptoExchange.Net.Attributes;
using CryptoExchange.Net.Converters.SystemTextJson;
using System.Text.Json.Serialization;

namespace Backpack.Net.Enums;

/// <summary>
/// Order side
/// </summary>
[JsonConverter(typeof(EnumConverter<OrderSide>))]
public enum OrderSide
{
    /// <summary>
    /// ["<c>Bid</c>"] Buy
    /// </summary>
    [Map("Bid")]
    Buy,
    /// <summary>
    /// ["<c>Ask</c>"] Sell
    /// </summary>
    [Map("Ask")]
    Sell,
}
