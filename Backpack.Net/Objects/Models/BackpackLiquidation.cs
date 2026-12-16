using Backpack.Net.Enums;
using System;
using System.Text.Json.Serialization;

namespace Backpack.Net.Objects.Models;

/// <summary>
/// Liquidation trade
/// </summary>
public record BackpackLiquidation : BackpackStreamEvent
{
    /// <summary>
    /// ["<c>T</c>"] Time the matching engine produced the update
    /// </summary>
    [JsonPropertyName("T")]
    public DateTime Timestamp { get; set; }
    /// <summary>
    /// ["<c>S</c>"] Side of the taker order, which may be different from the liquidated order
    /// </summary>
    [JsonPropertyName("S")]
    public OrderSide TakerSide { get; set; }
    /// <summary>
    /// ["<c>p</c>"] Trade price
    /// </summary>
    [JsonPropertyName("p")]
    public decimal Price { get; set; }
    /// <summary>
    /// ["<c>q</c>"] Traded quantity
    /// </summary>
    [JsonPropertyName("q")]
    public decimal Quantity { get; set; }
}
