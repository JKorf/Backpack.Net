using System;
using System.Text.Json.Serialization;

namespace Backpack.Net.Objects.Models;

/// <summary>
/// Public trade
/// </summary>
public record BackpackTrade
{
    /// <summary>
    /// ["<c>id</c>"] Trade ID
    /// </summary>
    [JsonPropertyName("id")]
    public long? Id { get; set; }
    /// <summary>
    /// ["<c>price</c>"] Trade price
    /// </summary>
    [JsonPropertyName("price")]
    public decimal Price { get; set; }
    /// <summary>
    /// ["<c>quantity</c>"] Base asset quantity
    /// </summary>
    [JsonPropertyName("quantity")]
    public decimal Quantity { get; set; }
    /// <summary>
    /// ["<c>quoteQuantity</c>"] Quote asset quantity
    /// </summary>
    [JsonPropertyName("quoteQuantity")]
    public decimal QuoteQuantity { get; set; }
    /// <summary>
    /// ["<c>timestamp</c>"] Trade time
    /// </summary>
    [JsonPropertyName("timestamp")]
    public DateTime Timestamp { get; set; }
    /// <summary>
    /// ["<c>isBuyerMaker</c>"] Whether the buyer was the maker
    /// </summary>
    [JsonPropertyName("isBuyerMaker")]
    public bool IsBuyerMaker { get; set; }
}
