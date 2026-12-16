using Backpack.Net.Enums;
using System;
using System.Text.Json.Serialization;

namespace Backpack.Net.Objects.Models;

/// <summary>
/// Account withdrawal
/// </summary>
public record BackpackWithdrawal
{
    /// <summary>
    /// ["<c>id</c>"] Withdrawal ID
    /// </summary>
    [JsonPropertyName("id")]
    public int Id { get; set; }
    /// <summary>
    /// ["<c>blockchain</c>"] Withdrawal network
    /// </summary>
    [JsonPropertyName("blockchain")]
    public string Network { get; set; } = string.Empty;
    /// <summary>
    /// ["<c>clientId</c>"] Client-supplied ID
    /// </summary>
    [JsonPropertyName("clientId")]
    public string? ClientId { get; set; }
    /// <summary>
    /// ["<c>identifier</c>"] Withdrawal transaction identifier
    /// </summary>
    [JsonPropertyName("identifier")]
    public string? Identifier { get; set; }
    /// <summary>
    /// ["<c>quantity</c>"] Withdrawal quantity
    /// </summary>
    [JsonPropertyName("quantity")]
    public decimal Quantity { get; set; }
    /// <summary>
    /// ["<c>fee</c>"] Withdrawal fee
    /// </summary>
    [JsonPropertyName("fee")]
    public decimal Fee { get; set; }
    /// <summary>
    /// ["<c>fiatFee</c>"] Fee in the fiat asset
    /// </summary>
    [JsonPropertyName("fiatFee")]
    public decimal? FiatFee { get; set; }
    /// <summary>
    /// ["<c>fiatState</c>"] Fiat withdrawal status at Equals Money
    /// </summary>
    [JsonPropertyName("fiatState")]
    public EqualsMoneyWithdrawalState? FiatStatus { get; set; }
    /// <summary>
    /// ["<c>fiatSymbol</c>"] Fiat asset
    /// </summary>
    [JsonPropertyName("fiatSymbol")]
    public FiatAsset? FiatAsset { get; set; }
    /// <summary>
    /// ["<c>providerId</c>"] Payment provider ID
    /// </summary>
    [JsonPropertyName("providerId")]
    public string? ProviderId { get; set; }
    /// <summary>
    /// ["<c>symbol</c>"] Withdrawn asset
    /// </summary>
    [JsonPropertyName("symbol")]
    public string Asset { get; set; } = string.Empty;
    /// <summary>
    /// ["<c>status</c>"] Withdrawal status
    /// </summary>
    [JsonPropertyName("status")]
    public WithdrawalStatus Status { get; set; }
    /// <summary>
    /// ["<c>subaccountId</c>"] Requesting subaccount ID
    /// </summary>
    [JsonPropertyName("subaccountId")]
    public int? SubAccountId { get; set; }
    /// <summary>
    /// ["<c>toAddress</c>"] Destination address
    /// </summary>
    [JsonPropertyName("toAddress")]
    public string ToAddress { get; set; } = string.Empty;
    /// <summary>
    /// ["<c>transactionHash</c>"] Network transaction hash
    /// </summary>
    [JsonPropertyName("transactionHash")]
    public string? TransactionHash { get; set; }
    /// <summary>
    /// ["<c>createdAt</c>"] Withdrawal creation time
    /// </summary>
    [JsonPropertyName("createdAt")]
    public DateTime CreateTime { get; set; }
    /// <summary>
    /// ["<c>isInternal</c>"] Whether this is an internal transfer
    /// </summary>
    [JsonPropertyName("isInternal")]
    public bool IsInternal { get; set; }
    /// <summary>
    /// ["<c>bankName</c>"] Bank name
    /// </summary>
    [JsonPropertyName("bankName")]
    public string? BankName { get; set; }
    /// <summary>
    /// ["<c>bankIdentifier</c>"] Bank identifier
    /// </summary>
    [JsonPropertyName("bankIdentifier")]
    public string? BankIdentifier { get; set; }
    /// <summary>
    /// ["<c>accountIdentifier</c>"] Account identifier
    /// </summary>
    [JsonPropertyName("accountIdentifier")]
    public string? AccountIdentifier { get; set; }
    /// <summary>
    /// ["<c>triggerAt</c>"] Scheduled withdrawal time
    /// </summary>
    [JsonPropertyName("triggerAt")]
    public DateTime? TriggerTime { get; set; }
}
