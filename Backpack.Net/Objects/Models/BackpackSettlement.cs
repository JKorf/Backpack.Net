using Backpack.Net.Enums;
using System;
using System.Text.Json.Serialization;

namespace Backpack.Net.Objects.Models;

/// <summary>
/// Account settlement
/// </summary>
public record BackpackSettlement
{
    /// <summary>
    /// ["<c>quantity</c>"] Settled quantity
    /// </summary>
    [JsonPropertyName("quantity")]
    public decimal Quantity { get; set; }
    /// <summary>
    /// ["<c>source</c>"] Reason for settlement
    /// </summary>
    [JsonPropertyName("source")]
    public SettlementSource Source { get; set; }
    /// <summary>
    /// ["<c>subaccountId</c>"] Subaccount ID
    /// </summary>
    [JsonPropertyName("subaccountId")]
    public int? SubAccountId { get; set; }
    /// <summary>
    /// ["<c>timestamp</c>"] Settlement time
    /// </summary>
    [JsonPropertyName("timestamp")]
    public DateTime Timestamp { get; set; }
    /// <summary>
    /// ["<c>userId</c>"] User ID
    /// </summary>
    [JsonPropertyName("userId")]
    public int UserId { get; set; }
    /// <summary>
    /// ["<c>positionId</c>"] Related position ID
    /// </summary>
    [JsonPropertyName("positionId")]
    public string? PositionId { get; set; }
    /// <summary>
    /// ["<c>engineSequence</c>"] Matching engine sequence number
    /// </summary>
    [JsonPropertyName("engineSequence")]
    public long? EngineSequence { get; set; }
}
