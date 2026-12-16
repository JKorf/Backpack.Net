using Backpack.Net.Enums;
using System;
using System.Text.Json.Serialization;

namespace Backpack.Net.Objects.Models;

/// <summary>
/// Open position snapshot or position change
/// </summary>
public record BackpackPositionUpdate : IBackpackStreamEvent
{
    /// <summary>
    /// ["<c>e</c>"] Event type, absent on initial snapshots
    /// </summary>
    [JsonPropertyName("e")]
    public StreamEventType? EventType { get; set; }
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
    /// ["<c>s</c>"] Symbol
    /// </summary>
    [JsonPropertyName("s")]
    public string Symbol { get; set; } = string.Empty;
    /// <summary>
    /// ["<c>A</c>"] Margin mode when reported
    /// </summary>
    [JsonPropertyName("A")]
    public MarginMode? MarginMode { get; set; }
    /// <summary>
    /// ["<c>i</c>"] Position ID
    /// </summary>
    [JsonPropertyName("i")]
    public ulong PositionId { get; set; }
    /// <summary>
    /// ["<c>B</c>"] Entry price
    /// </summary>
    [JsonPropertyName("B")]
    public decimal? EntryPrice { get; set; }
    /// <summary>
    /// ["<c>M</c>"] Mark price
    /// </summary>
    [JsonPropertyName("M")]
    public decimal? MarkPrice { get; set; }
    /// <summary>
    /// ["<c>P</c>"] Unrealized profit and loss
    /// </summary>
    [JsonPropertyName("P")]
    public decimal? UnrealizedPnl { get; set; }
    /// <summary>
    /// ["<c>Q</c>"] Net quantity including open orders
    /// </summary>
    [JsonPropertyName("Q")]
    public decimal? NetExposureQuantity { get; set; }
    /// <summary>
    /// ["<c>b</c>"] Break even price
    /// </summary>
    [JsonPropertyName("b")]
    public decimal? BreakEvenPrice { get; set; }
    /// <summary>
    /// ["<c>f</c>"] Initial margin fraction
    /// </summary>
    [JsonPropertyName("f")]
    public decimal? InitialMarginFraction { get; set; }
    /// <summary>
    /// ["<c>l</c>"] Deprecated leverage value, always zero
    /// </summary>
    [JsonPropertyName("l")]
    public decimal? Leverage { get; set; }
    /// <summary>
    /// ["<c>m</c>"] Maintenance margin fraction
    /// </summary>
    [JsonPropertyName("m")]
    public decimal? MaintenanceMarginFraction { get; set; }
    /// <summary>
    /// ["<c>n</c>"] Net exposure notional
    /// </summary>
    [JsonPropertyName("n")]
    public decimal? NetExposureNotional { get; set; }
    /// <summary>
    /// ["<c>p</c>"] Realized profit and loss
    /// </summary>
    [JsonPropertyName("p")]
    public decimal RealizedPnl { get; set; }
    /// <summary>
    /// ["<c>q</c>"] Signed quantity, positive for long and negative for short
    /// </summary>
    [JsonPropertyName("q")]
    public decimal? NetQuantity { get; set; }
}
