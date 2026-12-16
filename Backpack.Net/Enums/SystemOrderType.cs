using CryptoExchange.Net.Attributes;
using CryptoExchange.Net.Converters.SystemTextJson;
using System.Text.Json.Serialization;

namespace Backpack.Net.Enums;

/// <summary>
/// Reason for an exchange-generated order
/// </summary>
[JsonConverter(typeof(EnumConverter<SystemOrderType>))]
public enum SystemOrderType
{
    /// <summary>
    /// ["<c>CollateralConversion</c>"] Collateral conversion
    /// </summary>
    [Map("CollateralConversion")]
    CollateralConversion,
    /// <summary>
    /// ["<c>FutureExpiry</c>"] Future expiry
    /// </summary>
    [Map("FutureExpiry")]
    FutureExpiry,
    /// <summary>
    /// ["<c>LiquidatePositionOnAdl</c>"] Position liquidation by auto-deleveraging
    /// </summary>
    [Map("LiquidatePositionOnAdl")]
    LiquidatePositionOnAdl,
    /// <summary>
    /// ["<c>LiquidatePositionOnBook</c>"] Liquidate position on book
    /// </summary>
    [Map("LiquidatePositionOnBook")]
    LiquidatePositionOnBook,
    /// <summary>
    /// ["<c>LiquidatePositionOnBackstop</c>"] Liquidate position on backstop
    /// </summary>
    [Map("LiquidatePositionOnBackstop")]
    LiquidatePositionOnBackstop,
    /// <summary>
    /// ["<c>OrderBookClosed</c>"] Order book closed
    /// </summary>
    [Map("OrderBookClosed")]
    OrderBookClosed,
}
