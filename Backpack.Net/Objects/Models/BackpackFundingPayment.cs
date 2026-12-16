using System;
using System.Text.Json.Serialization;

namespace Backpack.Net.Objects.Models;

/// <summary>
/// Futures funding payment
/// </summary>
public record BackpackFundingPayment
{
    /// <summary>
    /// ["<c>userId</c>"] User ID
    /// </summary>
    [JsonPropertyName("userId")]
    public int UserId { get; set; }
    /// <summary>
    /// ["<c>subaccountId</c>"] Subaccount ID
    /// </summary>
    [JsonPropertyName("subaccountId")]
    public int? SubAccountId { get; set; }
    /// <summary>
    /// ["<c>symbol</c>"] Symbol
    /// </summary>
    [JsonPropertyName("symbol")]
    public string Symbol { get; set; } = string.Empty;
    /// <summary>
    /// ["<c>quantity</c>"] Funding quantity, positive when received and negative when paid
    /// </summary>
    [JsonPropertyName("quantity")]
    public decimal Quantity { get; set; }
    /// <summary>
    /// ["<c>intervalEndTimestamp</c>"] End of the funding interval
    /// </summary>
    [JsonPropertyName("intervalEndTimestamp")]
    public DateTime IntervalEndTimestamp { get; set; }
    /// <summary>
    /// ["<c>fundingRate</c>"] Funding rate for the interval
    /// </summary>
    [JsonPropertyName("fundingRate")]
    public decimal FundingRate { get; set; }
}
