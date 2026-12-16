using Backpack.Net.Enums;
using System;
using System.Text.Json.Serialization;

namespace Backpack.Net.Objects.Models;

/// <summary>
/// Indicative quote for a stock order
/// </summary>
public record BackpackStockIndicativeQuote
{
    /// <summary>
    /// ["<c>symbol</c>"] Stock symbol
    /// </summary>
    [JsonPropertyName("symbol")]
    public string Symbol { get; set; } = string.Empty;
    /// <summary>
    /// ["<c>side</c>"] Order side
    /// </summary>
    [JsonPropertyName("side")]
    public OrderSide Side { get; set; }
    /// <summary>
    /// ["<c>quantity</c>"] Requested share quantity
    /// </summary>
    [JsonPropertyName("quantity")]
    public decimal Quantity { get; set; }
    /// <summary>
    /// ["<c>available</c>"] Whether a quote is available
    /// </summary>
    [JsonPropertyName("available")]
    public bool Available { get; set; }
    /// <summary>
    /// ["<c>reason</c>"] Reason no quote is available
    /// </summary>
    [JsonPropertyName("reason")]
    public QuoteUnavailableReason? Reason { get; set; }
    /// <summary>
    /// ["<c>price</c>"] Limit price of the quote
    /// </summary>
    [JsonPropertyName("price")]
    public decimal? Price { get; set; }
    /// <summary>
    /// ["<c>estimatedPrice</c>"] Estimated settlement price
    /// </summary>
    [JsonPropertyName("estimatedPrice")]
    public decimal? EstimatedPrice { get; set; }
    /// <summary>
    /// ["<c>quoteQuantity</c>"] Quantity in the quote asset
    /// </summary>
    [JsonPropertyName("quoteQuantity")]
    public decimal? QuoteQuantity { get; set; }
    /// <summary>
    /// ["<c>restingLimitBound</c>"] Limit price boundary for a resting order
    /// </summary>
    [JsonPropertyName("restingLimitBound")]
    public decimal? RestingLimitBound { get; set; }
    /// <summary>
    /// ["<c>session</c>"] Trading session
    /// </summary>
    [JsonPropertyName("session")]
    public string? Session { get; set; }
    /// <summary>
    /// ["<c>quantityFilter</c>"] Order quantity limits
    /// </summary>
    [JsonPropertyName("quantityFilter")]
    public BackpackStockQuantityFilter? QuantityFilter { get; set; }
    /// <summary>
    /// ["<c>publishedAt</c>"] Quote publication time
    /// </summary>
    [JsonPropertyName("publishedAt")]
    public DateTime? PublishTime { get; set; }
    /// <summary>
    /// ["<c>lastClose</c>"] Closing price of the previous regular session
    /// </summary>
    [JsonPropertyName("lastClose")]
    public decimal? LastClosePrice { get; set; }
}

/// <summary>
/// Stock quote quantity limits
/// </summary>
public record BackpackStockQuantityFilter
{
    /// <summary>
    /// ["<c>minQuantity</c>"] Minimum order quantity
    /// </summary>
    [JsonPropertyName("minQuantity")]
    public decimal MinimumQuantity { get; set; }
    /// <summary>
    /// ["<c>maxQuantity</c>"] Maximum order quantity
    /// </summary>
    [JsonPropertyName("maxQuantity")]
    public decimal? MaximumQuantity { get; set; }
    /// <summary>
    /// ["<c>stepSize</c>"] Quantity increment
    /// </summary>
    [JsonPropertyName("stepSize")]
    public decimal StepQuantity { get; set; }
}
