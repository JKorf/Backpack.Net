using System.Text.Json.Serialization;

namespace Backpack.Net.Objects.Models;

/// <summary>
/// Account balance for one asset
/// </summary>
public record BackpackBalance
{
    /// <summary>
    /// ["<c>symbol</c>"] Asset symbol from the balance dictionary key
    /// </summary>
    [JsonIgnore]
    public string Asset { get; set; } = string.Empty;
    /// <summary>
    /// ["<c>available</c>"] Available quantity
    /// </summary>
    [JsonPropertyName("available")]
    public decimal Available { get; set; }
    /// <summary>
    /// ["<c>locked</c>"] Quantity reserved for open orders
    /// </summary>
    [JsonPropertyName("locked")]
    public decimal Locked { get; set; }
    /// <summary>
    /// ["<c>staked</c>"] Staked quantity
    /// </summary>
    [JsonPropertyName("staked")]
    public decimal Staked { get; set; }
}
