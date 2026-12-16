using Backpack.Net.Enums;
using System;
using System.Text.Json.Serialization;

namespace Backpack.Net.Objects.Models;

/// <summary>
/// Funding payment for an open position
/// </summary>
public record BackpackFundingPaymentUpdate : BackpackStreamEvent
{
    /// <summary>
    /// ["<c>T</c>"] Time the engine produced the event
    /// </summary>
    [JsonPropertyName("T")]
    public DateTime Timestamp { get; set; }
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
    /// ["<c>I</c>"] Funding interval end time
    /// </summary>
    [JsonPropertyName("I")]
    public DateTime IntervalEndTime { get; set; }
    /// <summary>
    /// ["<c>f</c>"] Funding rate
    /// </summary>
    [JsonPropertyName("f")]
    public decimal FundingRate { get; set; }
    /// <summary>
    /// ["<c>q</c>"] Payment quantity, positive for credits and negative for debits
    /// </summary>
    [JsonPropertyName("q")]
    public decimal Quantity { get; set; }
}
