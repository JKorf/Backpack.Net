using CryptoExchange.Net.Attributes;
using CryptoExchange.Net.Converters.SystemTextJson;
using System.Text.Json.Serialization;

namespace Backpack.Net.Enums;

/// <summary>
/// Price used to calculate K-lines
/// </summary>
[JsonConverter(typeof(EnumConverter<KlinePriceType>))]
public enum KlinePriceType
{
    /// <summary>
    /// ["<c>Last</c>"] Last trade price
    /// </summary>
    [Map("Last")]
    Last,
    /// <summary>
    /// ["<c>Index</c>"] Index price
    /// </summary>
    [Map("Index")]
    Index,
    /// <summary>
    /// ["<c>Mark</c>"] Mark price
    /// </summary>
    [Map("Mark")]
    Mark,
}
