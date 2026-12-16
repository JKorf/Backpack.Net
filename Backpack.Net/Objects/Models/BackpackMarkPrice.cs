using System;
using System.Text.Json.Serialization;

namespace Backpack.Net.Objects.Models;

/// <summary>
/// Mark price and current funding data
/// </summary>
public record BackpackMarkPrice
{
    /// <summary>
    /// ["<c>symbol</c>"] Symbol name
    /// </summary>
    [JsonPropertyName("symbol")]
    public string Symbol { get; set; } = string.Empty;
    /// <summary>
    /// ["<c>markPrice</c>"] Mark price
    /// </summary>
    [JsonPropertyName("markPrice")]
    public decimal MarkPrice { get; set; }
    /// <summary>
    /// ["<c>indexPrice</c>"] Index price for perpetual symbols
    /// </summary>
    [JsonPropertyName("indexPrice")]
    public decimal? IndexPrice { get; set; }
    /// <summary>
    /// ["<c>fundingRate</c>"] Funding rate for the current interval
    /// </summary>
    [JsonPropertyName("fundingRate")]
    public decimal? FundingRate { get; set; }
    /// <summary>
    /// ["<c>nextFundingTimestamp</c>"] Next funding payment time
    /// </summary>
    [JsonPropertyName("nextFundingTimestamp")]
    public DateTime? NextFundingTime { get; set; }
}
