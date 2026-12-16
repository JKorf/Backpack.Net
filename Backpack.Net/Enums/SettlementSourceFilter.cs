using CryptoExchange.Net.Attributes;
using CryptoExchange.Net.Converters.SystemTextJson;
using System.Text.Json.Serialization;

namespace Backpack.Net.Enums;

/// <summary>
/// Settlement history filter
/// </summary>
[JsonConverter(typeof(EnumConverter<SettlementSourceFilter>))]
public enum SettlementSourceFilter
{
    /// <summary>
    /// ["<c>BackstopLiquidation</c>"] Backstop liquidation
    /// </summary>
    [Map("BackstopLiquidation")]
    BackstopLiquidation,
    /// <summary>
    /// ["<c>FundingPayment</c>"] Funding payment
    /// </summary>
    [Map("FundingPayment")]
    FundingPayment,
    /// <summary>
    /// ["<c>RealizePnl</c>"] Realized profit and loss
    /// </summary>
    [Map("RealizePnl")]
    RealizePnl,
    /// <summary>
    /// ["<c>TradingFees</c>"] Trading fees
    /// </summary>
    [Map("TradingFees")]
    TradingFees,
    /// <summary>
    /// ["<c>TradingFeesSystem</c>"] System trading fees
    /// </summary>
    [Map("TradingFeesSystem")]
    TradingFeesSystem,
}
