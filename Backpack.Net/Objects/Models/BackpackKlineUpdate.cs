using System;
using System.Text.Json.Serialization;

namespace Backpack.Net.Objects.Models;

/// <summary>
/// Candle from Backpack or an external provider
/// </summary>
public record BackpackKlineUpdate : BackpackStreamEvent
{
    /// <summary>
    /// ["<c>t</c>"] Candle start time
    /// </summary>
    [JsonPropertyName("t")]
    public DateTime OpenTime { get; set; }
    /// <summary>
    /// ["<c>T</c>"] Candle end time
    /// </summary>
    [JsonPropertyName("T")]
    public DateTime CloseTime { get; set; }
    /// <summary>
    /// ["<c>X</c>"] Whether this is the final update for this candle
    /// </summary>
    [JsonPropertyName("X")]
    public bool IsClosed { get; set; }
    /// <summary>
    /// ["<c>o</c>"] Open price
    /// </summary>
    [JsonPropertyName("o")]
    public decimal? OpenPrice { get; set; }
    /// <summary>
    /// ["<c>h</c>"] High price
    /// </summary>
    [JsonPropertyName("h")]
    public decimal? HighPrice { get; set; }
    /// <summary>
    /// ["<c>l</c>"] Low price
    /// </summary>
    [JsonPropertyName("l")]
    public decimal? LowPrice { get; set; }
    /// <summary>
    /// ["<c>c</c>"] Close price
    /// </summary>
    [JsonPropertyName("c")]
    public decimal? ClosePrice { get; set; }
    /// <summary>
    /// ["<c>v</c>"] Base asset volume
    /// </summary>
    [JsonPropertyName("v")]
    public decimal? Volume { get; set; }
    /// <summary>
    /// ["<c>n</c>"] Number of trades
    /// </summary>
    [JsonPropertyName("n")]
    public long TradeCount { get; set; }
}
