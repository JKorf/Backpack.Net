using CryptoExchange.Net.Attributes;
using CryptoExchange.Net.Converters.SystemTextJson;
using System.Text.Json.Serialization;

namespace Backpack.Net.Enums;

/// <summary>
/// Source of an order update
/// </summary>
[JsonConverter(typeof(EnumConverter<OrderOrigin>))]
public enum OrderOrigin
{
    /// <summary>
    /// ["<c>USER</c>"] User order
    /// </summary>
    [Map("USER")]
    User,
    /// <summary>
    /// ["<c>LIQUIDATION_AUTOCLOSE</c>"] Liquidation
    /// </summary>
    [Map("LIQUIDATION_AUTOCLOSE")]
    Liquidation,
    /// <summary>
    /// ["<c>ADL_AUTOCLOSE</c>"] Automatic deleveraging
    /// </summary>
    [Map("ADL_AUTOCLOSE")]
    AutoDeleveraging,
    /// <summary>
    /// ["<c>COLLATERAL_CONVERSION</c>"] Collateral conversion
    /// </summary>
    [Map("COLLATERAL_CONVERSION")]
    CollateralConversion,
    /// <summary>
    /// ["<c>SETTLEMENT_AUTOCLOSE</c>"] Settlement of a dated symbol
    /// </summary>
    [Map("SETTLEMENT_AUTOCLOSE")]
    Settlement,
    /// <summary>
    /// ["<c>BACKSTOP_LIQUIDITY_PROVIDER</c>"] Backstop liquidity provider
    /// </summary>
    [Map("BACKSTOP_LIQUIDITY_PROVIDER")]
    BackstopLiquidityProvider,
    /// <summary>
    /// ["<c>ORDER_BOOK_CLOSED</c>"] Order book closed
    /// </summary>
    [Map("ORDER_BOOK_CLOSED")]
    OrderBookClosed
}
