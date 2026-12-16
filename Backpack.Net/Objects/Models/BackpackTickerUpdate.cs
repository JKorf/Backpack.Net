using System.Text.Json.Serialization;

namespace Backpack.Net.Objects.Models;

/// <summary>
/// Rolling 24-hour statistics from Backpack or an external provider
/// </summary>
public record BackpackTickerUpdate : BackpackStreamEvent
{
    /// <summary>
    /// ["<c>o</c>"] First price in the last 24 hours
    /// </summary>
    [JsonPropertyName("o")]
    public decimal? FirstPrice { get; set; }
    /// <summary>
    /// ["<c>c</c>"] Last price in the last 24 hours
    /// </summary>
    [JsonPropertyName("c")]
    public decimal? LastPrice { get; set; }
    /// <summary>
    /// ["<c>h</c>"] Highest price in the last 24 hours
    /// </summary>
    [JsonPropertyName("h")]
    public decimal? HighPrice { get; set; }
    /// <summary>
    /// ["<c>l</c>"] Lowest price in the last 24 hours
    /// </summary>
    [JsonPropertyName("l")]
    public decimal? LowPrice { get; set; }
    /// <summary>
    /// ["<c>v</c>"] Base asset volume
    /// </summary>
    [JsonPropertyName("v")]
    public decimal Volume { get; set; }
    /// <summary>
    /// ["<c>V</c>"] Quote asset volume
    /// </summary>
    [JsonPropertyName("V")]
    public decimal QuoteVolume { get; set; }
    /// <summary>
    /// ["<c>n</c>"] Number of trades
    /// </summary>
    [JsonPropertyName("n")]
    public long TradeCount { get; set; }
}
