using Backpack.Net.Enums;
using System;
using System.Text.Json.Serialization;

namespace Backpack.Net.Objects.Models;

/// <summary>
/// Borrow or lend history entry
/// </summary>
public record BackpackBorrowLendMovement
{
    /// <summary>
    /// ["<c>positionId</c>"] Position ID
    /// </summary>
    [JsonPropertyName("positionId")]
    public string PositionId { get; set; } = string.Empty;
    /// <summary>
    /// ["<c>symbol</c>"] Asset
    /// </summary>
    [JsonPropertyName("symbol")]
    public string Asset { get; set; } = string.Empty;
    /// <summary>
    /// ["<c>eventType</c>"] Type of operation
    /// </summary>
    [JsonPropertyName("eventType")]
    public BorrowLendEventType EventType { get; set; }
    /// <summary>
    /// ["<c>source</c>"] Source of the operation
    /// </summary>
    [JsonPropertyName("source")]
    public BorrowLendSource Source { get; set; }
    /// <summary>
    /// ["<c>quantity</c>"] Quantity of the operation
    /// </summary>
    [JsonPropertyName("quantity")]
    public decimal Quantity { get; set; }
    /// <summary>
    /// ["<c>positionQuantity</c>"] Position quantity after the operation
    /// </summary>
    [JsonPropertyName("positionQuantity")]
    public decimal PositionQuantity { get; set; }
    /// <summary>
    /// ["<c>timestamp</c>"] Time of the operation
    /// </summary>
    [JsonPropertyName("timestamp")]
    public DateTime Timestamp { get; set; }
    /// <summary>
    /// ["<c>spotMarginOrderId</c>"] Associated spot margin order ID
    /// </summary>
    [JsonPropertyName("spotMarginOrderId")]
    public string? SpotMarginOrderId { get; set; }
}
