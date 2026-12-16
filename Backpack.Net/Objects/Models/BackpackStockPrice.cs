using Backpack.Net.Enums;
using System;
using System.Text.Json.Serialization;

namespace Backpack.Net.Objects.Models;

/// <summary>
/// Stock price from the external provider
/// </summary>
public record BackpackStockPrice : IBackpackStreamEvent
{
    /// <summary>
    /// ["<c>e</c>"] Event type
    /// </summary>
    [JsonPropertyName("e")]
    public StreamEventType EventType { get; set; }
    /// <summary>
    /// ["<c>timestamp</c>"] Provider time
    /// </summary>
    [JsonPropertyName("timestamp")]
    public DateTime EventTime { get; set; }
    /// <summary>
    /// ["<c>symbol</c>"] Stock ticker
    /// </summary>
    [JsonPropertyName("symbol")]
    public string Symbol { get; set; } = string.Empty;
    /// <summary>
    /// ["<c>ask</c>"] Ask price
    /// </summary>
    [JsonPropertyName("ask")]
    public decimal? AskPrice { get; set; }
    /// <summary>
    /// ["<c>bid</c>"] Bid price
    /// </summary>
    [JsonPropertyName("bid")]
    public decimal? BidPrice { get; set; }
    /// <summary>
    /// ["<c>mid</c>"] Mid price
    /// </summary>
    [JsonPropertyName("mid")]
    public decimal MidPrice { get; set; }
    /// <summary>
    /// ["<c>session</c>"] Provider trading session
    /// </summary>
    [JsonPropertyName("session")]
    public string? Session { get; set; }
}
