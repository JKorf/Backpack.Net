using Backpack.Net.Enums;
using System;
using System.Text.Json.Serialization;

namespace Backpack.Net.Objects.Models;

/// <summary>
/// Absolute asset balance following a change
/// </summary>
public record BackpackBalanceUpdate : IBackpackStreamEvent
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
    /// ["<c>T</c>"] Time the engine produced the event
    /// </summary>
    [JsonPropertyName("T")]
    public DateTime Timestamp { get; set; }
    /// <summary>
    /// ["<c>a</c>"] Asset
    /// </summary>
    [JsonPropertyName("a")]
    public string Asset { get; set; } = string.Empty;
    /// <summary>
    /// ["<c>A</c>"] Available quantity
    /// </summary>
    [JsonPropertyName("A")]
    public decimal Available { get; set; }
    /// <summary>
    /// ["<c>L</c>"] Locked quantity
    /// </summary>
    [JsonPropertyName("L")]
    public decimal Locked { get; set; }
    /// <summary>
    /// ["<c>S</c>"] Staked quantity
    /// </summary>
    [JsonPropertyName("S")]
    public decimal Staked { get; set; }

    string? IBackpackStreamEvent.Symbol => null;
}
