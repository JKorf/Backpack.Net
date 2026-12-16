using Backpack.Net.Enums;
using System;
using System.Text.Json.Serialization;

namespace Backpack.Net.Objects.Models;

/// <summary>
/// Best bid and ask for a symbol. An empty side has no price or quantity.
/// </summary>
public record BackpackBookTicker : IBackpackStreamEvent
{
    /// <summary>
    /// ["<c>e</c>"] Event type
    /// </summary>
    [JsonPropertyName("e")]
    public StreamEventType EventType { get; set; }
    /// <summary>
    /// ["<c>E</c>"] Time the WebSocket server sent the update
    /// </summary>
    [JsonPropertyName("E")]
    public DateTime EventTime { get; set; }
    /// <summary>
    /// ["<c>T</c>"] Time the matching engine produced the update
    /// </summary>
    [JsonPropertyName("T")]
    public DateTime Timestamp { get; set; }
    /// <summary>
    /// ["<c>s</c>"] Symbol
    /// </summary>
    [JsonPropertyName("s")]
    public string Symbol { get; set; } = string.Empty;
    /// <summary>
    /// ["<c>u</c>"] Update ID
    /// </summary>
    [JsonPropertyName("u")]
    public long UpdateId { get; set; }
    /// <summary>
    /// ["<c>b</c>"] Best bid price
    /// </summary>
    [JsonPropertyName("b")]
    public decimal? BestBidPrice { get; set; }
    /// <summary>
    /// ["<c>B</c>"] Quantity at the best bid
    /// </summary>
    [JsonPropertyName("B")]
    public decimal? BestBidQuantity { get; set; }
    /// <summary>
    /// ["<c>a</c>"] Best ask price
    /// </summary>
    [JsonPropertyName("a")]
    public decimal? BestAskPrice { get; set; }
    /// <summary>
    /// ["<c>A</c>"] Quantity at the best ask
    /// </summary>
    [JsonPropertyName("A")]
    public decimal? BestAskQuantity { get; set; }
}
