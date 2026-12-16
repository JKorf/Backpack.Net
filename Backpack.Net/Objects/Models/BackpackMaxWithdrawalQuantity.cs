using System.Text.Json.Serialization;

namespace Backpack.Net.Objects.Models;

/// <summary>
/// Withdrawal capacity for an asset
/// </summary>
public record BackpackMaxWithdrawalQuantity
{
    /// <summary>
    /// ["<c>symbol</c>"] Asset to withdraw
    /// </summary>
    [JsonPropertyName("symbol")]
    public string Asset { get; set; } = string.Empty;
    /// <summary>
    /// ["<c>maxWithdrawalQuantity</c>"] Maximum quantity that can be withdrawn
    /// </summary>
    [JsonPropertyName("maxWithdrawalQuantity")]
    public decimal MaxWithdrawalQuantity { get; set; }
    /// <summary>
    /// ["<c>autoBorrow</c>"] Whether automatic borrowing was requested
    /// </summary>
    [JsonPropertyName("autoBorrow")]
    public bool? AutoBorrow { get; set; }
    /// <summary>
    /// ["<c>autoLendRedeem</c>"] Whether automatic redemption of lent assets was requested
    /// </summary>
    [JsonPropertyName("autoLendRedeem")]
    public bool? AutoLendRedeem { get; set; }
}
