using Backpack.Net.Enums;
using System;
using System.Text.Json.Serialization;

namespace Backpack.Net.Objects.Models;

/// <summary>
/// Indicative stock RFQ quote
/// </summary>
public record BackpackStockIndicativeQuoteUpdate : IBackpackStreamEvent
{
    /// <summary>
    /// ["<c>e</c>"] Event type
    /// </summary>
    [JsonPropertyName("e")]
    public StreamEventType EventType { get; set; }
    /// <summary>
    /// ["<c>timestamp</c>"] Quote publication time
    /// </summary>
    [JsonPropertyName("timestamp")]
    public DateTime EventTime { get; set; }
    /// <summary>
    /// ["<c>symbol</c>"] Stock ticker
    /// </summary>
    [JsonPropertyName("symbol")]
    public string Symbol { get; set; } = string.Empty;
    /// <summary>
    /// ["<c>ask</c>"] Limit price for a buyer
    /// </summary>
    [JsonPropertyName("ask")]
    public decimal? AskPrice { get; set; }
    /// <summary>
    /// ["<c>bid</c>"] Limit price for a seller
    /// </summary>
    [JsonPropertyName("bid")]
    public decimal? BidPrice { get; set; }
    /// <summary>
    /// ["<c>estimatedAsk</c>"] Estimated settlement price for a buyer
    /// </summary>
    [JsonPropertyName("estimatedAsk")]
    public decimal? EstimatedAskPrice { get; set; }
    /// <summary>
    /// ["<c>estimatedBid</c>"] Estimated settlement price for a seller
    /// </summary>
    [JsonPropertyName("estimatedBid")]
    public decimal? EstimatedBidPrice { get; set; }
    /// <summary>
    /// ["<c>maxQuantity</c>"] Maximum RFQ quantity
    /// </summary>
    [JsonPropertyName("maxQuantity")]
    public decimal? MaximumQuantity { get; set; }
    /// <summary>
    /// ["<c>minQuantity</c>"] Minimum RFQ quantity
    /// </summary>
    [JsonPropertyName("minQuantity")]
    public decimal? MinimumQuantity { get; set; }
    /// <summary>
    /// ["<c>stepSize</c>"] Quantity increment
    /// </summary>
    [JsonPropertyName("stepSize")]
    public decimal? StepQuantity { get; set; }
    /// <summary>
    /// ["<c>reason</c>"] Reason no quote is available
    /// </summary>
    [JsonPropertyName("reason")]
    public QuoteUnavailableReason? Reason { get; set; }
    /// <summary>
    /// ["<c>session</c>"] Trading session
    /// </summary>
    [JsonPropertyName("session")]
    public string? Session { get; set; }
}
