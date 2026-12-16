using Backpack.Net.Enums;
using System;
using System.Text.Json.Serialization;

namespace Backpack.Net.Objects.Models;

/// <summary>
/// Account order change including individual trade details
/// </summary>
public record BackpackOrderUpdate : BackpackStreamEvent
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
    /// ["<c>i</c>"] Order ID
    /// </summary>
    [JsonPropertyName("i")]
    public string Id { get; set; } = string.Empty;
    /// <summary>
    /// ["<c>c</c>"] Client order ID
    /// </summary>
    [JsonPropertyName("c")]
    public long? ClientId { get; set; }
    /// <summary>
    /// ["<c>H</c>"] Strategy ID
    /// </summary>
    [JsonPropertyName("H")]
    public ulong? StrategyId { get; set; }
    /// <summary>
    /// ["<c>I</c>"] Related order ID
    /// </summary>
    [JsonPropertyName("I")]
    public string? RelatedOrderId { get; set; }
    /// <summary>
    /// ["<c>O</c>"] Source of the update
    /// </summary>
    [JsonPropertyName("O")]
    public OrderOrigin Origin { get; set; }
    /// <summary>
    /// ["<c>o</c>"] Order type
    /// </summary>
    [JsonPropertyName("o")]
    public OrderType OrderType { get; set; }
    /// <summary>
    /// ["<c>S</c>"] Side
    /// </summary>
    [JsonPropertyName("S")]
    public OrderSide Side { get; set; }
    /// <summary>
    /// ["<c>X</c>"] Status
    /// </summary>
    [JsonPropertyName("X")]
    public OrderStatus Status { get; set; }
    /// <summary>
    /// ["<c>f</c>"] Time in force
    /// </summary>
    [JsonPropertyName("f")]
    public TimeInForce TimeInForce { get; set; }
    /// <summary>
    /// ["<c>V</c>"] Self trade prevention
    /// </summary>
    [JsonPropertyName("V")]
    public SelfTradePrevention SelfTradePrevention { get; set; }
    /// <summary>
    /// ["<c>R</c>"] Expiry reason
    /// </summary>
    [JsonPropertyName("R")]
    public OrderExpiryReason? ExpiryReason { get; set; }
    /// <summary>
    /// ["<c>r</c>"] Reduce only
    /// </summary>
    [JsonPropertyName("r")]
    public bool ReduceOnly { get; set; }
    /// <summary>
    /// ["<c>y</c>"] Post only
    /// </summary>
    [JsonPropertyName("y")]
    public bool? PostOnly { get; set; }
    /// <summary>
    /// ["<c>p</c>"] Limit price
    /// </summary>
    [JsonPropertyName("p")]
    public decimal? Price { get; set; }
    /// <summary>
    /// ["<c>q</c>"] Quantity
    /// </summary>
    [JsonPropertyName("q")]
    public decimal? Quantity { get; set; }
    /// <summary>
    /// ["<c>Q</c>"] Quote quantity
    /// </summary>
    [JsonPropertyName("Q")]
    public decimal? QuoteQuantity { get; set; }
    /// <summary>
    /// ["<c>z</c>"] Cumulative executed quantity
    /// </summary>
    [JsonPropertyName("z")]
    public decimal ExecutedQuantity { get; set; }
    /// <summary>
    /// ["<c>Z</c>"] Cumulative executed quote quantity
    /// </summary>
    [JsonPropertyName("Z")]
    public decimal ExecutedQuoteQuantity { get; set; }
    /// <summary>
    /// ["<c>t</c>"] Trade ID
    /// </summary>
    [JsonPropertyName("t")]
    public long? TradeId { get; set; }
    /// <summary>
    /// ["<c>L</c>"] Trade price
    /// </summary>
    [JsonPropertyName("L")]
    public decimal? TradePrice { get; set; }
    /// <summary>
    /// ["<c>l</c>"] Trade quantity
    /// </summary>
    [JsonPropertyName("l")]
    public decimal? TradeQuantity { get; set; }
    /// <summary>
    /// ["<c>m</c>"] Whether the order was the maker
    /// </summary>
    [JsonPropertyName("m")]
    public bool? IsMaker { get; set; }
    /// <summary>
    /// ["<c>N</c>"] Fee asset
    /// </summary>
    [JsonPropertyName("N")]
    public string? FeeAsset { get; set; }
    /// <summary>
    /// ["<c>n</c>"] Fee
    /// </summary>
    [JsonPropertyName("n")]
    public decimal? Fee { get; set; }
    /// <summary>
    /// ["<c>P</c>"] Trigger price
    /// </summary>
    [JsonPropertyName("P")]
    public decimal? TriggerPrice { get; set; }
    /// <summary>
    /// ["<c>B</c>"] Trigger price type
    /// </summary>
    [JsonPropertyName("B")]
    public TriggerPriceType? TriggerPriceType { get; set; }
    /// <summary>
    /// ["<c>Y</c>"] Trigger quantity
    /// </summary>
    [JsonPropertyName("Y")]
    public decimal? TriggerQuantity { get; set; }
    /// <summary>
    /// ["<c>a</c>"] Take profit trigger price
    /// </summary>
    [JsonPropertyName("a")]
    public decimal? TakeProfitTriggerPrice { get; set; }
    /// <summary>
    /// ["<c>d</c>"] Take profit trigger price type
    /// </summary>
    [JsonPropertyName("d")]
    public TriggerPriceType? TakeProfitTriggerPriceType { get; set; }
    /// <summary>
    /// ["<c>j</c>"] Take profit limit price
    /// </summary>
    [JsonPropertyName("j")]
    public decimal? TakeProfitLimitPrice { get; set; }
    /// <summary>
    /// ["<c>b</c>"] Stop loss trigger price
    /// </summary>
    [JsonPropertyName("b")]
    public decimal? StopLossTriggerPrice { get; set; }
    /// <summary>
    /// ["<c>g</c>"] Stop loss trigger price type
    /// </summary>
    [JsonPropertyName("g")]
    public TriggerPriceType? StopLossTriggerPriceType { get; set; }
    /// <summary>
    /// ["<c>k</c>"] Stop loss limit price
    /// </summary>
    [JsonPropertyName("k")]
    public decimal? StopLossLimitPrice { get; set; }
}
