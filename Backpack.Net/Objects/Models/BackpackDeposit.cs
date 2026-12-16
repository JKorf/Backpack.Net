using Backpack.Net.Enums;
using System;
using System.Text.Json.Serialization;

namespace Backpack.Net.Objects.Models;

/// <summary>
/// Account deposit
/// </summary>
public record BackpackDeposit
{
    /// <summary>
    /// ["<c>id</c>"] Deposit ID
    /// </summary>
    [JsonPropertyName("id")]
    public int Id { get; set; }
    /// <summary>
    /// ["<c>toAddress</c>"] Destination address
    /// </summary>
    [JsonPropertyName("toAddress")]
    public string? ToAddress { get; set; }
    /// <summary>
    /// ["<c>fromAddress</c>"] Source address
    /// </summary>
    [JsonPropertyName("fromAddress")]
    public string? FromAddress { get; set; }
    /// <summary>
    /// ["<c>source</c>"] Network or payment provider
    /// </summary>
    [JsonPropertyName("source")]
    public string Source { get; set; } = string.Empty;
    /// <summary>
    /// ["<c>status</c>"] Deposit status
    /// </summary>
    [JsonPropertyName("status")]
    public DepositStatus Status { get; set; }
    /// <summary>
    /// ["<c>transactionHash</c>"] Network transaction hash
    /// </summary>
    [JsonPropertyName("transactionHash")]
    public string? TransactionHash { get; set; }
    /// <summary>
    /// ["<c>symbol</c>"] Deposited asset
    /// </summary>
    [JsonPropertyName("symbol")]
    public string Asset { get; set; } = string.Empty;
    /// <summary>
    /// ["<c>quantity</c>"] Deposited quantity
    /// </summary>
    [JsonPropertyName("quantity")]
    public decimal Quantity { get; set; }
    /// <summary>
    /// ["<c>createdAt</c>"] Deposit creation time
    /// </summary>
    [JsonPropertyName("createdAt")]
    public DateTime CreateTime { get; set; }
    /// <summary>
    /// ["<c>fiatAmount</c>"] Deposited fiat quantity
    /// </summary>
    [JsonPropertyName("fiatAmount")]
    public decimal? FiatQuantity { get; set; }
    /// <summary>
    /// ["<c>fiatCurrency</c>"] Fiat asset
    /// </summary>
    [JsonPropertyName("fiatCurrency")]
    public FiatAsset? FiatAsset { get; set; }
    /// <summary>
    /// ["<c>institutionBic</c>"] Bank identifier code
    /// </summary>
    [JsonPropertyName("institutionBic")]
    public string? InstitutionBic { get; set; }
    /// <summary>
    /// ["<c>institutionName</c>"] Originating bank
    /// </summary>
    [JsonPropertyName("institutionName")]
    public string? InstitutionName { get; set; }
    /// <summary>
    /// ["<c>platformMemo</c>"] Memo supplied by the platform
    /// </summary>
    [JsonPropertyName("platformMemo")]
    public string? PlatformMemo { get; set; }
}
