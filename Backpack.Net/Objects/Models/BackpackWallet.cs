using System.Text.Json.Serialization;

namespace Backpack.Net.Objects.Models;

/// <summary>
/// Public exchange wallet
/// </summary>
public record BackpackWallet
{
    /// <summary>
    /// ["<c>blockchain</c>"] Wallet network
    /// </summary>
    [JsonPropertyName("blockchain")]
    public string Network { get; set; } = string.Empty;
    /// <summary>
    /// ["<c>address</c>"] Wallet address
    /// </summary>
    [JsonPropertyName("address")]
    public string Address { get; set; } = string.Empty;
}
