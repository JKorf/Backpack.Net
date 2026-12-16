using Backpack.Net.Enums;
using System;
using System.Text.Json.Serialization;

namespace Backpack.Net.Objects.Models;

/// <summary>
/// Trade executed for the account
/// </summary>
public record BackpackUserTrade
{
    /// <summary>
    /// ["<c>orderId</c>"] Exchange order ID
    /// </summary>
    [JsonPropertyName("orderId")]
    public string OrderId { get; set; } = string.Empty;
    /// <summary>
    /// ["<c>clientId</c>"] Client order ID
    /// </summary>
    [JsonPropertyName("clientId")]
    public string? ClientId { get; set; }
    /// <summary>
    /// ["<c>tradeId</c>"] Trade ID
    /// </summary>
    [JsonPropertyName("tradeId")]
    public long? TradeId { get; set; }
    /// <summary>
    /// ["<c>symbol</c>"] Trading symbol
    /// </summary>
    [JsonPropertyName("symbol")]
    public string Symbol { get; set; } = string.Empty;
    /// <summary>
    /// ["<c>side</c>"] Order side
    /// </summary>
    [JsonPropertyName("side")]
    public OrderSide Side { get; set; }
    /// <summary>
    /// ["<c>price</c>"] Execution price
    /// </summary>
    [JsonPropertyName("price")]
    public decimal Price { get; set; }
    /// <summary>
    /// ["<c>quantity</c>"] Executed base asset quantity
    /// </summary>
    [JsonPropertyName("quantity")]
    public decimal Quantity { get; set; }
    /// <summary>
    /// ["<c>fee</c>"] Trading fee
    /// </summary>
    [JsonPropertyName("fee")]
    public decimal Fee { get; set; }
    /// <summary>
    /// ["<c>feeSymbol</c>"] Asset used to pay the fee
    /// </summary>
    [JsonPropertyName("feeSymbol")]
    public string FeeAsset { get; set; } = string.Empty;
    /// <summary>
    /// ["<c>isMaker</c>"] Whether the account provided liquidity
    /// </summary>
    [JsonPropertyName("isMaker")]
    public bool IsMaker { get; set; }
    /// <summary>
    /// ["<c>systemOrderType</c>"] Reason for a system-generated order
    /// </summary>
    [JsonPropertyName("systemOrderType")]
    public SystemOrderType? SystemOrderType { get; set; }
    /// <summary>
    /// ["<c>timestamp</c>"] Trade time in UTC
    /// </summary>
    [JsonPropertyName("timestamp")]
    public DateTime Timestamp { get; set; }
}
