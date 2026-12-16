using CryptoExchange.Net.Attributes;
using CryptoExchange.Net.Converters.SystemTextJson;
using System.Text.Json.Serialization;

namespace Backpack.Net.Enums;

/// <summary>
/// User trade history filter
/// </summary>
[JsonConverter(typeof(EnumConverter<TradeType>))]
public enum TradeType
{
    /// <summary>
    /// ["<c>User</c>"] User
    /// </summary>
    [Map("User")]
    User,
    /// <summary>
    /// ["<c>BookLiquidation</c>"] Book liquidation
    /// </summary>
    [Map("BookLiquidation")]
    BookLiquidation,
    /// <summary>
    /// ["<c>Adl</c>"] Auto-deleveraging
    /// </summary>
    [Map("Adl")]
    Adl,
    /// <summary>
    /// ["<c>Backstop</c>"] Backstop
    /// </summary>
    [Map("Backstop")]
    Backstop,
    /// <summary>
    /// ["<c>Liquidation</c>"] Liquidation
    /// </summary>
    [Map("Liquidation")]
    Liquidation,
    /// <summary>
    /// ["<c>AllLiquidation</c>"] All liquidation
    /// </summary>
    [Map("AllLiquidation")]
    AllLiquidation,
    /// <summary>
    /// ["<c>CollateralConversion</c>"] Collateral conversion
    /// </summary>
    [Map("CollateralConversion")]
    CollateralConversion,
    /// <summary>
    /// ["<c>CollateralConversionAndSpotLiquidation</c>"] Collateral conversion and spot liquidation
    /// </summary>
    [Map("CollateralConversionAndSpotLiquidation")]
    CollateralConversionAndSpotLiquidation,
}
