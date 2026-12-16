using System;
using System.Text.Json.Serialization;

namespace Backpack.Net.Objects.Models;

/// <summary>
/// Historical borrow and lend pool snapshot
/// </summary>
public record BackpackBorrowLendHistory
{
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
}
