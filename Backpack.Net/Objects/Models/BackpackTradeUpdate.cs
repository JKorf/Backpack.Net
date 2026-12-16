using System;
using System.Text.Json.Serialization;

namespace Backpack.Net.Objects.Models;

/// <summary>
/// Public trade
/// </summary>
public record BackpackTradeUpdate : BackpackStreamEvent
{
    /// <summary>
    /// ["<c>T</c>"] Time the matching engine produced the update
    /// </summary>
    [JsonPropertyName("T")]
    public DateTime Timestamp { get; set; }
    /// <summary>
    /// ["<c>t</c>"] Trade ID, sequential per symbol
    /// </summary>
    [JsonPropertyName("t")]
    public long Id { get; set; }
    /// <summary>
    /// ["<c>a</c>"] Seller order ID
    /// </summary>
    [JsonPropertyName("a")]
    public string SellerOrderId { get; set; } = string.Empty;
    /// <summary>
    /// ["<c>b</c>"] Buyer order ID
    /// </summary>
    [JsonPropertyName("b")]
    public string BuyerOrderId { get; set; } = string.Empty;
    /// <summary>
    /// ["<c>m</c>"] Whether the buyer was the maker
    /// </summary>
    [JsonPropertyName("m")]
    public bool IsBuyerMaker { get; set; }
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
