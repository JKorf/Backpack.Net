using Backpack.Net.Enums;
using System;
using System.Text.Json.Serialization;

namespace Backpack.Net.Objects.Models;

/// <summary>
/// Borrow and lend pool for an asset
/// </summary>
public record BackpackBorrowLendSymbol
{
    /// <summary>
    /// ["<c>symbol</c>"] Pool asset
    /// </summary>
    [JsonPropertyName("symbol")]
    public string Asset { get; set; } = string.Empty;
    /// <summary>
    /// ["<c>state</c>"] Pool status
    /// </summary>
    [JsonPropertyName("state")]
    public BorrowLendStatus Status { get; set; }
    /// <summary>
    /// ["<c>assetMarkPrice</c>"] Mark price of the asset
    /// </summary>
    [JsonPropertyName("assetMarkPrice")]
    public decimal? MarkPrice { get; set; }
    /// <summary>
    /// ["<c>borrowInterestRate</c>"] Interest rate paid by borrowers
    /// </summary>
    [JsonPropertyName("borrowInterestRate")]
    public decimal BorrowInterestRate { get; set; }
    /// <summary>
    /// ["<c>borrowedQuantity</c>"] Total quantity borrowed
    /// </summary>
    [JsonPropertyName("borrowedQuantity")]
    public decimal BorrowedQuantity { get; set; }
    /// <summary>
    /// ["<c>lendInterestRate</c>"] Interest rate earned by lenders
    /// </summary>
    [JsonPropertyName("lendInterestRate")]
    public decimal LendInterestRate { get; set; }
    /// <summary>
    /// ["<c>lentQuantity</c>"] Total quantity lent
    /// </summary>
    [JsonPropertyName("lentQuantity")]
    public decimal LentQuantity { get; set; }
    /// <summary>
    /// ["<c>timestamp</c>"] Snapshot time
    /// </summary>
    [JsonPropertyName("timestamp")]
    public DateTime Timestamp { get; set; }
    /// <summary>
    /// ["<c>utilization</c>"] Fraction of the pool in use
    /// </summary>
    [JsonPropertyName("utilization")]
    public decimal Utilization { get; set; }
    /// <summary>
    /// ["<c>fee</c>"] Pool fee
    /// </summary>
    [JsonPropertyName("fee")]
    public decimal Fee { get; set; }
    /// <summary>
    /// ["<c>openBorrowLendLimit</c>"] Limit on outstanding borrows and lends
    /// </summary>
    [JsonPropertyName("openBorrowLendLimit")]
    public decimal OpenBorrowLendLimit { get; set; }
    /// <summary>
    /// ["<c>maxUtilization</c>"] Maximum utilization
    /// </summary>
    [JsonPropertyName("maxUtilization")]
    public decimal MaxUtilization { get; set; }
    /// <summary>
    /// ["<c>optimalUtilization</c>"] Target utilization
    /// </summary>
    [JsonPropertyName("optimalUtilization")]
    public decimal OptimalUtilization { get; set; }
    /// <summary>
    /// ["<c>throttleUtilizationThreshold</c>"] Utilization threshold for throttling
    /// </summary>
    [JsonPropertyName("throttleUtilizationThreshold")]
    public decimal ThrottleUtilizationThreshold { get; set; }
    /// <summary>
    /// ["<c>throttleUtilizationBound</c>"] Current utilization ceiling
    /// </summary>
    [JsonPropertyName("throttleUtilizationBound")]
    public decimal ThrottleUtilizationBound { get; set; }
    /// <summary>
    /// ["<c>throttleUpdateFraction</c>"] Fraction used to adjust the utilization ceiling
    /// </summary>
    [JsonPropertyName("throttleUpdateFraction")]
    public decimal ThrottleUpdateFraction { get; set; }
    /// <summary>
    /// ["<c>stepSize</c>"] Quantity increment
    /// </summary>
    [JsonPropertyName("stepSize")]
    public decimal StepQuantity { get; set; }
}
