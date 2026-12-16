using System;
using System.Text.Json.Serialization;

namespace Backpack.Net.Objects.Models;

/// <summary>
/// Mark price and funding information
/// </summary>
public record BackpackMarkPriceUpdate : BackpackStreamEvent
{
    /// <summary>
    /// ["<c>T</c>"] Time the matching engine produced the update
    /// </summary>
    [JsonPropertyName("T")]
    public DateTime Timestamp { get; set; }
    /// <summary>
    /// ["<c>p</c>"] Mark price
    /// </summary>
    [JsonPropertyName("p")]
    public decimal MarkPrice { get; set; }
    /// <summary>
    /// ["<c>i</c>"] Index price
    /// </summary>
    [JsonPropertyName("i")]
    public decimal? IndexPrice { get; set; }
    /// <summary>
    /// ["<c>f</c>"] Estimated funding rate for the current interval
    /// </summary>
    [JsonPropertyName("f")]
    public decimal? FundingRate { get; set; }
    /// <summary>
    /// ["<c>n</c>"] Next funding time
    /// </summary>
    [JsonPropertyName("n")]
    public DateTime? NextFundingTime { get; set; }
}
