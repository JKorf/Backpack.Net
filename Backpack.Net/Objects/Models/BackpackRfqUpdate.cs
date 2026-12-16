using Backpack.Net.Enums;
using System;
using System.Text.Json.Serialization;

namespace Backpack.Net.Objects.Models;

/// <summary>
/// Request for quote or quote event
/// </summary>
public record BackpackRfqUpdate : BackpackStreamEvent
{
    /// <summary>
    /// ["<c>T</c>"] Time the engine produced the event
    /// </summary>
    [JsonPropertyName("T")]
    public DateTime Timestamp { get; set; }
    /// <summary>
    /// ["<c>R</c>"] Request for quote ID
    /// </summary>
    [JsonPropertyName("R")]
    public ulong RfqId { get; set; }
    /// <summary>
    /// ["<c>u</c>"] Quote ID
    /// </summary>
    [JsonPropertyName("u")]
    public ulong? QuoteId { get; set; }
    /// <summary>
    /// ["<c>C</c>"] Client request or quote ID
    /// </summary>
    [JsonPropertyName("C")]
    public long? ClientId { get; set; }
    /// <summary>
    /// ["<c>X</c>"] Request or quote status
    /// </summary>
    [JsonPropertyName("X")]
    public OrderStatus Status { get; set; }
    /// <summary>
    /// ["<c>S</c>"] Account side of the trade
    /// </summary>
    [JsonPropertyName("S")]
    public OrderSide? Side { get; set; }
    /// <summary>
    /// ["<c>o</c>"] System order type
    /// </summary>
    [JsonPropertyName("o")]
    public SystemOrderType? SystemOrderType { get; set; }
    /// <summary>
    /// ["<c>p</c>"] Quote, trade or limit price
    /// </summary>
    [JsonPropertyName("p")]
    public decimal? Price { get; set; }
    /// <summary>
    /// ["<c>q</c>"] Requested base quantity
    /// </summary>
    [JsonPropertyName("q")]
    public decimal? Quantity { get; set; }
    /// <summary>
    /// ["<c>Q</c>"] Requested quote quantity
    /// </summary>
    [JsonPropertyName("Q")]
    public decimal? QuoteQuantity { get; set; }
    /// <summary>
    /// ["<c>l</c>"] Trade quantity
    /// </summary>
    [JsonPropertyName("l")]
    public decimal? TradeQuantity { get; set; }
    /// <summary>
    /// ["<c>L</c>"] Trade quote quantity
    /// </summary>
    [JsonPropertyName("L")]
    public decimal? TradeQuoteQuantity { get; set; }
    /// <summary>
    /// ["<c>z</c>"] Cumulative executed base quantity
    /// </summary>
    [JsonPropertyName("z")]
    public decimal? ExecutedQuantity { get; set; }
    /// <summary>
    /// ["<c>Z</c>"] Cumulative executed quote quantity
    /// </summary>
    [JsonPropertyName("Z")]
    public decimal? ExecutedQuoteQuantity { get; set; }
    /// <summary>
    /// ["<c>O</c>"] Limit order expiry time
    /// </summary>
    [JsonPropertyName("O")]
    public DateTime? OrderExpiryTime { get; set; }
    /// <summary>
    /// ["<c>w</c>"] Deadline for submitting quotes
    /// </summary>
    [JsonPropertyName("w")]
    public DateTime? SubmissionTime { get; set; }
    /// <summary>
    /// ["<c>W</c>"] Deadline for accepting a quote
    /// </summary>
    [JsonPropertyName("W")]
    public DateTime? ExpiryTime { get; set; }
}
