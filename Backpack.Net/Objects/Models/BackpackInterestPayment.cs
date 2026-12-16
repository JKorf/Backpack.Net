using Backpack.Net.Enums;
using System;
using System.Text.Json.Serialization;

namespace Backpack.Net.Objects.Models;

/// <summary>
/// Interest payment
/// </summary>
public record BackpackInterestPayment
{
    /// <summary>
    /// ["<c>paymentType</c>"] Type of payment
    /// </summary>
    [JsonPropertyName("paymentType")]
    public InterestPaymentType PaymentType { get; set; }
    /// <summary>
    /// ["<c>interestRate</c>"] Interest rate
    /// </summary>
    [JsonPropertyName("interestRate")]
    public decimal InterestRate { get; set; }
    /// <summary>
    /// ["<c>interval</c>"] Duration of the payment interval
    /// </summary>
    [JsonPropertyName("interval")]
    public long Interval { get; set; }
    /// <summary>
    /// ["<c>marketSymbol</c>"] Symbol associated with the payment
    /// </summary>
    [JsonPropertyName("marketSymbol")]
    public string Symbol { get; set; } = string.Empty;
    /// <summary>
    /// ["<c>positionId</c>"] Position ID
    /// </summary>
    [JsonPropertyName("positionId")]
    public string PositionId { get; set; } = string.Empty;
    /// <summary>
    /// ["<c>quantity</c>"] Payment quantity
    /// </summary>
    [JsonPropertyName("quantity")]
    public decimal Quantity { get; set; }
    /// <summary>
    /// ["<c>symbol</c>"] Payment asset
    /// </summary>
    [JsonPropertyName("symbol")]
    public string Asset { get; set; } = string.Empty;
    /// <summary>
    /// ["<c>timestamp</c>"] Payment time
    /// </summary>
    [JsonPropertyName("timestamp")]
    public DateTime Timestamp { get; set; }
}
