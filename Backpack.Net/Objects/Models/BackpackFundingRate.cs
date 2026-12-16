using System;
using System.Text.Json.Serialization;

namespace Backpack.Net.Objects.Models;

/// <summary>
/// Funding rate for a completed interval
/// </summary>
public record BackpackFundingRate
{
    /// <summary>
    /// ["<c>symbol</c>"] Symbol name
    /// </summary>
    [JsonPropertyName("symbol")]
    public string Symbol { get; set; } = string.Empty;
    /// <summary>
    /// ["<c>intervalEndTimestamp</c>"] End of the funding interval
    /// </summary>
    [JsonPropertyName("intervalEndTimestamp")]
    public DateTime IntervalEndTime { get; set; }
    /// <summary>
    /// ["<c>fundingRate</c>"] Funding rate for the interval
    /// </summary>
    [JsonPropertyName("fundingRate")]
    public decimal FundingRate { get; set; }
}
