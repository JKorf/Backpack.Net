using CryptoExchange.Net.Attributes;
using CryptoExchange.Net.Converters.SystemTextJson;
using System.Text.Json.Serialization;

namespace Backpack.Net.Enums;

/// <summary>
/// Asset class filter
/// </summary>
[JsonConverter(typeof(EnumConverter<AssetClass>))]
public enum AssetClass
{
    /// <summary>
    /// ["<c>CRYPTO</c>"] Crypto
    /// </summary>
    [Map("CRYPTO")]
    Crypto,
    /// <summary>
    /// ["<c>STOCK</c>"] Stock
    /// </summary>
    [Map("STOCK")]
    Stock,
}
