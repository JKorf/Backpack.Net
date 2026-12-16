using System;
using System.Text.Json.Serialization;

namespace Backpack.Net.Objects.Models;

/// <summary>
/// Incremental order book changes with absolute quantities
/// </summary>
public record BackpackOrderBookUpdate : BackpackStreamEvent
{
    /// <summary>
    /// ["<c>T</c>"] Time the matching engine produced the update
    /// </summary>
    [JsonPropertyName("T")]
    public DateTime Timestamp { get; set; }
    /// <summary>
    /// ["<c>U</c>"] First update ID in this message
    /// </summary>
    [JsonPropertyName("U")]
    public long FirstUpdateId { get; set; }
    /// <summary>
    /// ["<c>u</c>"] Last update ID in this message
    /// </summary>
    [JsonPropertyName("u")]
    public long LastUpdateId { get; set; }
    /// <summary>
    /// ["<c>a</c>"] Changed asks in ascending price order. Zero quantity removes a level.
    /// </summary>
    [JsonPropertyName("a")]
    public BackpackOrderBookEntry[] Asks { get; set; } = [];
    /// <summary>
    /// ["<c>b</c>"] Changed bids in ascending price order. Zero quantity removes a level.
    /// </summary>
    [JsonPropertyName("b")]
    public BackpackOrderBookEntry[] Bids { get; set; } = [];
}
