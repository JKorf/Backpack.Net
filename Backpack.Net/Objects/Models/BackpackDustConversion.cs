using System;
using System.Text.Json.Serialization;

namespace Backpack.Net.Objects.Models;

/// <summary>
/// Dust converted to USDC
/// </summary>
public record BackpackDustConversion
{
    /// <summary>
    /// ["<c>id</c>"] Conversion ID
    /// </summary>
    [JsonPropertyName("id")]
    public long Id { get; set; }
    /// <summary>
    /// ["<c>quantity</c>"] Quantity converted
    /// </summary>
    [JsonPropertyName("quantity")]
    public decimal Quantity { get; set; }
    /// <summary>
    /// ["<c>symbol</c>"] Converted asset
    /// </summary>
    [JsonPropertyName("symbol")]
    public string Asset { get; set; } = string.Empty;
    /// <summary>
    /// ["<c>usdcReceived</c>"] USDC received
    /// </summary>
    [JsonPropertyName("usdcReceived")]
    public decimal UsdcReceived { get; set; }
    /// <summary>
    /// ["<c>timestamp</c>"] Conversion time
    /// </summary>
    [JsonPropertyName("timestamp")]
    public DateTime Timestamp { get; set; }
}
