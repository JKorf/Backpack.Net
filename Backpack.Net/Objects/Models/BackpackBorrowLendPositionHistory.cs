using Backpack.Net.Enums;
using System;
using System.Text.Json.Serialization;

namespace Backpack.Net.Objects.Models;

/// <summary>
/// Historical borrow or lend position
/// </summary>
public record BackpackBorrowLendPositionHistory
{
    /// <summary>
    /// ["<c>positionId</c>"] Position ID
    /// </summary>
    [JsonPropertyName("positionId")]
    public string PositionId { get; set; } = string.Empty;
    /// <summary>
    /// ["<c>symbol</c>"] Asset
    /// </summary>
    [JsonPropertyName("symbol")]
    public string Asset { get; set; } = string.Empty;
    /// <summary>
    /// ["<c>side</c>"] Borrow or lend side
    /// </summary>
    [JsonPropertyName("side")]
    public BorrowLendSide Side { get; set; }
    /// <summary>
    /// ["<c>source</c>"] Initial source of the position
    /// </summary>
    [JsonPropertyName("source")]
    public BorrowLendSource Source { get; set; }
    /// <summary>
    /// ["<c>quantity</c>"] Position quantity
    /// </summary>
    [JsonPropertyName("quantity")]
    public decimal Quantity { get; set; }
    /// <summary>
    /// ["<c>cumulativeInterest</c>"] Cumulative interest paid or received
    /// </summary>
    [JsonPropertyName("cumulativeInterest")]
    public decimal CumulativeInterest { get; set; }
    /// <summary>
    /// ["<c>avgInterestRate</c>"] Average interest rate while the position was open
    /// </summary>
    [JsonPropertyName("avgInterestRate")]
    public decimal AverageInterestRate { get; set; }
    /// <summary>
    /// ["<c>createdAt</c>"] Time the position opened
    /// </summary>
    [JsonPropertyName("createdAt")]
    public DateTime CreatedAt { get; set; }
}
