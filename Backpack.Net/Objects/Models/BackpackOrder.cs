using Backpack.Net.Enums;
using System;
using System.Text.Json.Serialization;

namespace Backpack.Net.Objects.Models;

/// <summary>
/// Order details from the order book or order history
/// </summary>
public record BackpackOrder
{
    /// <summary>
    /// ["<c>id</c>"] Exchange order ID
    /// </summary>
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;
    /// <summary>
    /// ["<c>createdAt</c>"] Order creation time
    /// </summary>
    [JsonPropertyName("createdAt")]
    public DateTime CreateTime { get; set; }
    /// <summary>
    /// ["<c>status</c>"] Current order status
    /// </summary>
    [JsonPropertyName("status")]
    public OrderStatus Status { get; set; }
    /// <summary>
    /// ["<c>executedQuantity</c>"] Executed base asset quantity
    /// </summary>
    [JsonPropertyName("executedQuantity")]
    public decimal? ExecutedQuantity { get; set; }
    /// <summary>
    /// ["<c>executedQuoteQuantity</c>"] Executed quote asset quantity
    /// </summary>
    [JsonPropertyName("executedQuoteQuantity")]
    public decimal? ExecutedQuoteQuantity { get; set; }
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
    /// ["<c>orderType</c>"] Limit or market order
    /// </summary>
    [JsonPropertyName("orderType")]
    public OrderType OrderType { get; set; }
    /// <summary>
    /// ["<c>clientId</c>"] Client order ID
    /// </summary>
    [JsonPropertyName("clientId")]
    public long? ClientId { get; set; }
    /// <summary>
    /// ["<c>quantity</c>"] Quantity in the base asset
    /// </summary>
    [JsonPropertyName("quantity")]
    public decimal? Quantity { get; set; }
    /// <summary>
    /// ["<c>quoteQuantity</c>"] Quantity in the quote asset for a market order
    /// </summary>
    [JsonPropertyName("quoteQuantity")]
    public decimal? QuoteQuantity { get; set; }
    /// <summary>
    /// ["<c>price</c>"] Limit price
    /// </summary>
    [JsonPropertyName("price")]
    public decimal? Price { get; set; }
    /// <summary>
    /// ["<c>timeInForce</c>"] Order lifetime
    /// </summary>
    [JsonPropertyName("timeInForce")]
    public TimeInForce TimeInForce { get; set; }
    /// <summary>
    /// ["<c>postOnly</c>"] Only add liquidity to the order book
    /// </summary>
    [JsonPropertyName("postOnly")]
    public bool? PostOnly { get; set; }
    /// <summary>
    /// ["<c>reduceOnly</c>"] Only reduce the existing futures position
    /// </summary>
    [JsonPropertyName("reduceOnly")]
    public bool? ReduceOnly { get; set; }
    /// <summary>
    /// ["<c>selfTradePrevention</c>"] Action when matching against your own order
    /// </summary>
    [JsonPropertyName("selfTradePrevention")]
    public SelfTradePrevention SelfTradePrevention { get; set; }
    /// <summary>
    /// ["<c>triggerBy</c>"] Reference price for a conditional order
    /// </summary>
    [JsonPropertyName("triggerBy")]
    public TriggerPriceType? TriggerBy { get; set; }
    /// <summary>
    /// ["<c>triggerPrice</c>"] Conditional order trigger price
    /// </summary>
    [JsonPropertyName("triggerPrice")]
    public decimal? TriggerPrice { get; set; }
    /// <summary>
    /// ["<c>triggerQuantity</c>"] Conditional order trigger quantity
    /// </summary>
    [JsonPropertyName("triggerQuantity")]
    public decimal? TriggerQuantity { get; set; }
    /// <summary>
    /// ["<c>stopLossTriggerBy</c>"] Reference price for the stop loss
    /// </summary>
    [JsonPropertyName("stopLossTriggerBy")]
    public TriggerPriceType? StopLossTriggerBy { get; set; }
    /// <summary>
    /// ["<c>stopLossTriggerPrice</c>"] Stop loss trigger price
    /// </summary>
    [JsonPropertyName("stopLossTriggerPrice")]
    public decimal? StopLossTriggerPrice { get; set; }
    /// <summary>
    /// ["<c>stopLossLimitPrice</c>"] Limit price after the stop loss triggers
    /// </summary>
    [JsonPropertyName("stopLossLimitPrice")]
    public decimal? StopLossLimitPrice { get; set; }
    /// <summary>
    /// ["<c>takeProfitTriggerBy</c>"] Reference price for the take profit
    /// </summary>
    [JsonPropertyName("takeProfitTriggerBy")]
    public TriggerPriceType? TakeProfitTriggerBy { get; set; }
    /// <summary>
    /// ["<c>takeProfitTriggerPrice</c>"] Take profit trigger price
    /// </summary>
    [JsonPropertyName("takeProfitTriggerPrice")]
    public decimal? TakeProfitTriggerPrice { get; set; }
    /// <summary>
    /// ["<c>takeProfitLimitPrice</c>"] Limit price after the take profit triggers
    /// </summary>
    [JsonPropertyName("takeProfitLimitPrice")]
    public decimal? TakeProfitLimitPrice { get; set; }
    /// <summary>
    /// ["<c>slippageTolerance</c>"] Maximum allowed slippage
    /// </summary>
    [JsonPropertyName("slippageTolerance")]
    public decimal? SlippageTolerance { get; set; }
    /// <summary>
    /// ["<c>slippageToleranceType</c>"] Unit of slippage tolerance
    /// </summary>
    [JsonPropertyName("slippageToleranceType")]
    public SlippageToleranceType? SlippageToleranceType { get; set; }
    /// <summary>
    /// ["<c>triggeredAt</c>"] Time the order triggered
    /// </summary>
    [JsonPropertyName("triggeredAt")]
    public DateTime? TriggerTime { get; set; }
    /// <summary>
    /// ["<c>relatedOrderId</c>"] Related order ID
    /// </summary>
    [JsonPropertyName("relatedOrderId")]
    public string? RelatedOrderId { get; set; }
    /// <summary>
    /// ["<c>strategyId</c>"] Strategy ID
    /// </summary>
    [JsonPropertyName("strategyId")]
    public string? StrategyId { get; set; }
    /// <summary>
    /// ["<c>expiryReason</c>"] Reason the order expired
    /// </summary>
    [JsonPropertyName("expiryReason")]
    public OrderExpiryReason? ExpiryReason { get; set; }
    /// <summary>
    /// ["<c>systemOrderType</c>"] Reason for a system-generated order
    /// </summary>
    [JsonPropertyName("systemOrderType")]
    public SystemOrderType? SystemOrderType { get; set; }
}
