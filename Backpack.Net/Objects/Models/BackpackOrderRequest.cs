using Backpack.Net.Enums;
using System.Text.Json.Serialization;

namespace Backpack.Net.Objects.Models;

/// <summary>
/// Order parameters for batch placement
/// </summary>
public record BackpackOrderRequest
{
    /// <summary>
    /// Create an order for batch placement
    /// </summary>
    public BackpackOrderRequest(string symbol, OrderSide side, OrderType orderType)
    {
        Symbol = symbol;
        Side = side;
        OrderType = orderType;
    }

    /// <summary>
    /// ["<c>symbol</c>"] Trading symbol
    /// </summary>
    [JsonPropertyName("symbol")]
    public string Symbol { get; set; }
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
    /// ["<c>quantity</c>"] Base asset quantity. Required for limit orders. For market orders, specify this or QuoteQuantity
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
    public TimeInForce? TimeInForce { get; set; }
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
    public SelfTradePrevention? SelfTradePrevention { get; set; }
    /// <summary>
    /// ["<c>autoBorrow</c>"] Automatically borrow assets for a spot margin order
    /// </summary>
    [JsonPropertyName("autoBorrow")]
    public bool? AutoBorrow { get; set; }
    /// <summary>
    /// ["<c>autoBorrowRepay</c>"] Automatically repay borrowed assets
    /// </summary>
    [JsonPropertyName("autoBorrowRepay")]
    public bool? AutoBorrowRepay { get; set; }
    /// <summary>
    /// ["<c>autoLend</c>"] Automatically lend available assets
    /// </summary>
    [JsonPropertyName("autoLend")]
    public bool? AutoLend { get; set; }
    /// <summary>
    /// ["<c>autoLendRedeem</c>"] Automatically redeem lent assets
    /// </summary>
    [JsonPropertyName("autoLendRedeem")]
    public bool? AutoLendRedeem { get; set; }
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
}
