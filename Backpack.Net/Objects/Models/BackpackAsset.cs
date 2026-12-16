using System.Text.Json.Serialization;

namespace Backpack.Net.Objects.Models;

/// <summary>
/// Supported asset
/// </summary>
public record BackpackAsset
{
    /// <summary>
    /// ["<c>symbol</c>"] Asset symbol
    /// </summary>
    [JsonPropertyName("symbol")]
    public string Asset { get; set; } = string.Empty;
    /// <summary>
    /// ["<c>displayName</c>"] Display name
    /// </summary>
    [JsonPropertyName("displayName")]
    public string DisplayName { get; set; } = string.Empty;
    /// <summary>
    /// ["<c>coingeckoId</c>"] CoinGecko identifier
    /// </summary>
    [JsonPropertyName("coingeckoId")]
    public string? CoinGeckoId { get; set; }
    /// <summary>
    /// ["<c>tokens</c>"] Tokens available on each network
    /// </summary>
    [JsonPropertyName("tokens")]
    public BackpackToken[] Tokens { get; set; } = [];
}

/// <summary>
/// Deposit and withdrawal settings for a network
/// </summary>
public record BackpackToken
{
    /// <summary>
    /// ["<c>displayName</c>"] Token display name
    /// </summary>
    [JsonPropertyName("displayName")]
    public string DisplayName { get; set; } = string.Empty;
    /// <summary>
    /// ["<c>blockchain</c>"] Transfer network
    /// </summary>
    [JsonPropertyName("blockchain")]
    public string Network { get; set; } = string.Empty;
    /// <summary>
    /// ["<c>contractAddress</c>"] Token contract address
    /// </summary>
    [JsonPropertyName("contractAddress")]
    public string? ContractAddress { get; set; }
    /// <summary>
    /// ["<c>depositEnabled</c>"] Whether deposits are enabled
    /// </summary>
    [JsonPropertyName("depositEnabled")]
    public bool DepositEnabled { get; set; }
    /// <summary>
    /// ["<c>minimumDeposit</c>"] Minimum deposit quantity
    /// </summary>
    [JsonPropertyName("minimumDeposit")]
    public decimal MinimumDeposit { get; set; }
    /// <summary>
    /// ["<c>withdrawEnabled</c>"] Whether withdrawals are enabled
    /// </summary>
    [JsonPropertyName("withdrawEnabled")]
    public bool WithdrawalEnabled { get; set; }
    /// <summary>
    /// ["<c>minimumWithdrawal</c>"] Minimum withdrawal quantity
    /// </summary>
    [JsonPropertyName("minimumWithdrawal")]
    public decimal MinimumWithdrawal { get; set; }
    /// <summary>
    /// ["<c>maximumWithdrawal</c>"] Maximum withdrawal quantity
    /// </summary>
    [JsonPropertyName("maximumWithdrawal")]
    public decimal? MaximumWithdrawal { get; set; }
    /// <summary>
    /// ["<c>withdrawalFee</c>"] Withdrawal fee
    /// </summary>
    [JsonPropertyName("withdrawalFee")]
    public decimal WithdrawalFee { get; set; }
    /// <summary>
    /// ["<c>nativeDecimals</c>"] Decimal places on the network
    /// </summary>
    [JsonPropertyName("nativeDecimals")]
    public int? NativeDecimals { get; set; }
}
