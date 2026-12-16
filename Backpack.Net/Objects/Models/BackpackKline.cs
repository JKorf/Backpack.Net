using System;
using System.Text.Json.Serialization;

namespace Backpack.Net.Objects.Models;

/// <summary>
/// Price and volume for one K-line interval
/// </summary>
public record BackpackKline
{
    /// <summary>
    /// ["<c>start</c>"] Interval start time
    /// </summary>
    [JsonPropertyName("start")]
    public DateTime OpenTime { get; set; }
    /// <summary>
    /// ["<c>end</c>"] Interval end time
    /// </summary>
    [JsonPropertyName("end")]
    public DateTime CloseTime { get; set; }
    /// <summary>
    /// ["<c>open</c>"] Open price
    /// </summary>
    [JsonPropertyName("open")]
    public decimal? OpenPrice { get; set; }
    /// <summary>
    /// ["<c>high</c>"] High price
    /// </summary>
    [JsonPropertyName("high")]
    public decimal? HighPrice { get; set; }
    /// <summary>
    /// ["<c>low</c>"] Low price
    /// </summary>
    [JsonPropertyName("low")]
    public decimal? LowPrice { get; set; }
    /// <summary>
    /// ["<c>close</c>"] Close price
    /// </summary>
    [JsonPropertyName("close")]
    public decimal? ClosePrice { get; set; }
    /// <summary>
    /// ["<c>volume</c>"] Base asset volume
    /// </summary>
    [JsonPropertyName("volume")]
    public decimal Volume { get; set; }
    /// <summary>
    /// ["<c>quoteVolume</c>"] Quote asset volume
    /// </summary>
    [JsonPropertyName("quoteVolume")]
    public decimal QuoteVolume { get; set; }
    /// <summary>
    /// ["<c>trades</c>"] Number of trades
    /// </summary>
    [JsonPropertyName("trades")]
    public long TradeCount { get; set; }
}
