using CryptoExchange.Net.Converters;
using CryptoExchange.Net.Converters.SystemTextJson;
using CryptoExchange.Net.Interfaces;
using System;
using System.Text.Json.Serialization;

namespace Backpack.Net.Objects.Models;

/// <summary>
/// Order book snapshot
/// </summary>
public record BackpackOrderBook
{
    /// <summary>
    /// ["<c>asks</c>"] Sell orders by price
    /// </summary>
    [JsonPropertyName("asks")]
    public BackpackOrderBookEntry[] Asks { get; set; } = [];
    /// <summary>
    /// ["<c>bids</c>"] Buy orders by price
    /// </summary>
    [JsonPropertyName("bids")]
    public BackpackOrderBookEntry[] Bids { get; set; } = [];
    /// <summary>
    /// ["<c>lastUpdateId</c>"] Last update ID
    /// </summary>
    [JsonPropertyName("lastUpdateId")]
    public long LastUpdateId { get; set; }
    /// <summary>
    /// ["<c>timestamp</c>"] Matching engine timestamp
    /// </summary>
    [JsonPropertyName("timestamp")]
    public DateTime Timestamp { get; set; }
}

/// <summary>
/// Price level in an order book
/// </summary>
[JsonConverter(typeof(ArrayConverter<BackpackOrderBookEntry>))]
[SerializationModel]
public record BackpackOrderBookEntry : ISymbolOrderBookEntry
{
    /// <summary>
    /// ["<c>0</c>"] Price
    /// </summary>
    [ArrayProperty(0)]
    public decimal Price { get; set; }
    /// <summary>
    /// ["<c>1</c>"] Quantity at this price
    /// </summary>
    [ArrayProperty(1)]
    public decimal Quantity { get; set; }
}
