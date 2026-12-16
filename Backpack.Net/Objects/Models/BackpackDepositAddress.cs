using System.Text.Json.Serialization;

namespace Backpack.Net.Objects.Models;

/// <summary>
/// Deposit address on the requested network
/// </summary>
public record BackpackDepositAddress
{
    /// <summary>
    /// ["<c>address</c>"] Deposit address
    /// </summary>
    [JsonPropertyName("address")]
    public string Address { get; set; } = string.Empty;
}
