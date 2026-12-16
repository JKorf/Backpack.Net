using CryptoExchange.Net.Attributes;
using CryptoExchange.Net.Converters.SystemTextJson;
using System.Text.Json.Serialization;

namespace Backpack.Net.Enums;

/// <summary>
/// Origin of a settlement
/// </summary>
[JsonConverter(typeof(EnumConverter<SettlementSource>))]
public enum SettlementSource
{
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
    /// ["<c>BackstopProviderLiquidation</c>"] Backstop provider liquidation
    /// </summary>
    [Map("BackstopProviderLiquidation")]
    BackstopProviderLiquidation,
    /// <summary>
    /// ["<c>BackstopAdlLiquidation</c>"] Backstop auto-deleveraging liquidation
    /// </summary>
    [Map("BackstopAdlLiquidation")]
    BackstopAdlLiquidation,
    /// <summary>
    /// ["<c>BackstopLiquidityFundProceeds</c>"] Backstop liquidity fund proceeds
    /// </summary>
    [Map("BackstopLiquidityFundProceeds")]
    BackstopLiquidityFundProceeds,
    /// <summary>
    /// ["<c>SystemLiabilityTransfer</c>"] System liability transfer
    /// </summary>
    [Map("SystemLiabilityTransfer")]
    SystemLiabilityTransfer,
}
