using System.Text.Json.Serialization;

namespace Backpack.Net.Objects.Models;

/// <summary>
/// Account settings, fees and limits
/// </summary>
public record BackpackAccount
{
    /// <summary>
    /// ["<c>autoBorrowSettlements</c>"] Whether to borrow automatically during collateral reconciliation
    /// </summary>
    [JsonPropertyName("autoBorrowSettlements")]
    public bool AutoBorrowSettlements { get; set; }
    /// <summary>
    /// ["<c>autoLend</c>"] Whether to lend available balances automatically
    /// </summary>
    [JsonPropertyName("autoLend")]
    public bool AutoLend { get; set; }
    /// <summary>
    /// ["<c>autoRealizePnl</c>"] Deprecated by Backpack. Profit and loss are always realized continuously
    /// </summary>
    [JsonPropertyName("autoRealizePnl")]
    public bool AutoRealizePnl { get; set; }
    /// <summary>
    /// ["<c>autoRepayBorrows</c>"] Whether to repay borrows automatically using available balances
    /// </summary>
    [JsonPropertyName("autoRepayBorrows")]
    public bool AutoRepayBorrows { get; set; }
    /// <summary>
    /// ["<c>borrowLimit</c>"] Account borrowing limit
    /// </summary>
    [JsonPropertyName("borrowLimit")]
    public decimal BorrowLimit { get; set; }
    /// <summary>
    /// ["<c>futuresMakerFee</c>"] Futures maker fee in basis points. Negative for a rebate
    /// </summary>
    [JsonPropertyName("futuresMakerFee")]
    public decimal FuturesMakerFee { get; set; }
    /// <summary>
    /// ["<c>futuresTakerFee</c>"] Futures taker fee in basis points
    /// </summary>
    [JsonPropertyName("futuresTakerFee")]
    public decimal FuturesTakerFee { get; set; }
    /// <summary>
    /// ["<c>leverageLimit</c>"] Maximum leverage
    /// </summary>
    [JsonPropertyName("leverageLimit")]
    public decimal LeverageLimit { get; set; }
    /// <summary>
    /// ["<c>limitOrders</c>"] Number of open limit orders
    /// </summary>
    [JsonPropertyName("limitOrders")]
    public long LimitOrderCount { get; set; }
    /// <summary>
    /// ["<c>liquidating</c>"] Whether liquidation is in progress
    /// </summary>
    [JsonPropertyName("liquidating")]
    public bool Liquidating { get; set; }
    /// <summary>
    /// ["<c>positionLimit</c>"] Account position limit
    /// </summary>
    [JsonPropertyName("positionLimit")]
    public decimal PositionLimit { get; set; }
    /// <summary>
    /// ["<c>spotMakerFee</c>"] Spot maker fee in basis points. Negative for a rebate
    /// </summary>
    [JsonPropertyName("spotMakerFee")]
    public decimal SpotMakerFee { get; set; }
    /// <summary>
    /// ["<c>spotTakerFee</c>"] Spot taker fee in basis points
    /// </summary>
    [JsonPropertyName("spotTakerFee")]
    public decimal SpotTakerFee { get; set; }
    /// <summary>
    /// ["<c>triggerOrders</c>"] Number of open trigger orders
    /// </summary>
    [JsonPropertyName("triggerOrders")]
    public long TriggerOrderCount { get; set; }
}
