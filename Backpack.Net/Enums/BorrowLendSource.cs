using CryptoExchange.Net.Attributes;
using CryptoExchange.Net.Converters.SystemTextJson;
using System.Text.Json.Serialization;

namespace Backpack.Net.Enums;

/// <summary>
/// Source of a borrow or lend operation
/// </summary>
[JsonConverter(typeof(EnumConverter<BorrowLendSource>))]
public enum BorrowLendSource
{
    /// <summary>
    /// ["<c>AdlProvider</c>"] Auto-deleveraging provider
    /// </summary>
    [Map("AdlProvider")]
    AdlProvider,
    /// <summary>
    /// ["<c>AutoBorrowRepay</c>"] Automatic borrow repayment
    /// </summary>
    [Map("AutoBorrowRepay")]
    AutoBorrowRepay,
    /// <summary>
    /// ["<c>AutoLend</c>"] Automatic lending
    /// </summary>
    [Map("AutoLend")]
    AutoLend,
    /// <summary>
    /// ["<c>BackstopProvider</c>"] Backstop provider
    /// </summary>
    [Map("BackstopProvider")]
    BackstopProvider,
    /// <summary>
    /// ["<c>DustConversion</c>"] Dust conversion
    /// </summary>
    [Map("DustConversion")]
    DustConversion,
    /// <summary>
    /// ["<c>Interest</c>"] Interest
    /// </summary>
    [Map("Interest")]
    Interest,
    /// <summary>
    /// ["<c>Liquidation</c>"] Liquidation
    /// </summary>
    [Map("Liquidation")]
    Liquidation,
    /// <summary>
    /// ["<c>LiquidationAdl</c>"] Liquidation by auto-deleveraging
    /// </summary>
    [Map("LiquidationAdl")]
    LiquidationAdl,
    /// <summary>
    /// ["<c>LiquidationBackstop</c>"] Backstop liquidation
    /// </summary>
    [Map("LiquidationBackstop")]
    LiquidationBackstop,
    /// <summary>
    /// ["<c>Manual</c>"] Manual operation
    /// </summary>
    [Map("Manual")]
    Manual,
    /// <summary>
    /// ["<c>Reconciliation</c>"] Reconciliation
    /// </summary>
    [Map("Reconciliation")]
    Reconciliation,
    /// <summary>
    /// ["<c>Rfq</c>"] Request for quote
    /// </summary>
    [Map("Rfq")]
    Rfq,
    /// <summary>
    /// ["<c>SpotMargin</c>"] Spot margin order
    /// </summary>
    [Map("SpotMargin")]
    SpotMargin,
    /// <summary>
    /// ["<c>Withdrawal</c>"] Withdrawal
    /// </summary>
    [Map("Withdrawal")]
    Withdrawal
}
