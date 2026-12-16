using System.Text.Json.Serialization;

namespace Backpack.Net.Objects.Models;

/// <summary>
/// Open interest update
/// </summary>
public record BackpackOpenInterestUpdate : BackpackStreamEvent
{
    /// <summary>
    /// ["<c>o</c>"] Open interest in contracts
    /// </summary>
    [JsonPropertyName("o")]
    public decimal OpenInterest { get; set; }
}
