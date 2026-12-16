using CryptoExchange.Net.Attributes;
using CryptoExchange.Net.Converters.SystemTextJson;
using System.Text.Json.Serialization;

namespace Backpack.Net.Enums;

/// <summary>
/// Collateral haircut calculation
/// </summary>
[JsonConverter(typeof(EnumConverter<CollateralFunctionType>))]
public enum CollateralFunctionType
{
    /// <summary>
    /// ["<c>identity</c>"] Identity
    /// </summary>
    [Map("identity")]
    Identity,
    /// <summary>
    /// ["<c>inverseSqrt</c>"] Inverse square root
    /// </summary>
    [Map("inverseSqrt")]
    InverseSquareRoot,
}
