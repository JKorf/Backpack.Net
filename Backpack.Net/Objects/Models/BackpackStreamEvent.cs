using Backpack.Net.Enums;
using System;
using System.Text.Json.Serialization;

namespace Backpack.Net.Objects.Models;

internal interface IBackpackStreamEvent
{
    DateTime EventTime { get; }
    string? Symbol { get; }
}

/// <summary>
/// Common fields for market stream updates
/// </summary>
public abstract record BackpackStreamEvent : IBackpackStreamEvent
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
    /// ["<c>s</c>"] Symbol
    /// </summary>
    [JsonPropertyName("s")]
    public string Symbol { get; set; } = string.Empty;
}
