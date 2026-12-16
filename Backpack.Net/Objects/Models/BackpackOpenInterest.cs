using System;
using System.Text.Json.Serialization;

namespace Backpack.Net.Objects.Models;

/// <summary>
/// Open interest snapshot
/// </summary>
public record BackpackOpenInterest
{
    /// <summary>
    /// ["<c>symbol</c>"] Symbol name
    /// </summary>
    [JsonPropertyName("symbol")]
    public string Symbol { get; set; } = string.Empty;
    /// <summary>
    /// ["<c>openInterest</c>"] Current open interest
    /// </summary>
    [JsonPropertyName("openInterest")]
    public decimal? OpenInterest { get; set; }
    /// <summary>
    /// ["<c>timestamp</c>"] Time of the open interest snapshot
    /// </summary>
    [JsonPropertyName("timestamp")]
    public DateTime Timestamp { get; set; }
}
