using System.Text.Json.Serialization;

namespace Backpack.Net.Objects.Models;

/// <summary>
/// Symbol statistics for the requested interval
/// </summary>
public record BackpackTicker
{
    /// <summary>
    /// ["<c>symbol</c>"] Symbol name
    /// </summary>
    [JsonPropertyName("symbol")]
    public string Symbol { get; set; } = string.Empty;
    /// <summary>
    /// ["<c>firstPrice</c>"] First trade price
    /// </summary>
    [JsonPropertyName("firstPrice")]
    public decimal? FirstPrice { get; set; }
    /// <summary>
    /// ["<c>lastPrice</c>"] Last trade price
    /// </summary>
    [JsonPropertyName("lastPrice")]
    public decimal? LastPrice { get; set; }
    /// <summary>
    /// ["<c>priceChange</c>"] Last price minus first price
    /// </summary>
    [JsonPropertyName("priceChange")]
    public decimal? PriceChange { get; set; }
    /// <summary>
    /// ["<c>priceChangePercent</c>"] Relative price change as a fraction (0.01 means 1%)
    /// </summary>
    [JsonPropertyName("priceChangePercent")]
    public decimal? PriceChangePercent { get; set; }
    /// <summary>
    /// ["<c>high</c>"] Highest trade price
    /// </summary>
    [JsonPropertyName("high")]
    public decimal? HighPrice { get; set; }
    /// <summary>
    /// ["<c>low</c>"] Lowest trade price
    /// </summary>
    [JsonPropertyName("low")]
    public decimal? LowPrice { get; set; }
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
