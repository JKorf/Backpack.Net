using CryptoExchange.Net.Attributes;
using CryptoExchange.Net.Converters.SystemTextJson;
using System.Text.Json.Serialization;

namespace Backpack.Net.Enums;

/// <summary>
/// RWA type
/// </summary>
[JsonConverter(typeof(EnumConverter<RwaMarketType>))]
public enum RwaMarketType
{
    /// <summary>
    /// ["<c>STOCK</c>"] Stock
    /// </summary>
    [Map("STOCK")]
    Stock,
    /// <summary>
    /// ["<c>INDEX</c>"] Index
    /// </summary>
    [Map("INDEX")]
    Index,
    /// <summary>
    /// ["<c>COMMODITY</c>"] Commodity
    /// </summary>
    [Map("COMMODITY")]
    Commodity,
    /// <summary>
    /// ["<c>FX</c>"] Forex
    /// </summary>
    [Map("FX")]
    Forex,
}
