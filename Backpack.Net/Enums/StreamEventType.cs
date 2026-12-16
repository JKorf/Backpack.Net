using CryptoExchange.Net.Attributes;
using CryptoExchange.Net.Converters.SystemTextJson;
using System.Text.Json.Serialization;

namespace Backpack.Net.Enums;

/// <summary>
/// WebSocket event type
/// </summary>
[JsonConverter(typeof(EnumConverter<StreamEventType>))]
public enum StreamEventType
{
    /// <summary>
    /// ["<c>bookTicker</c>"] Best bid and ask update
    /// </summary>
    [Map("bookTicker")]
    BookTicker,
    /// <summary>
    /// ["<c>depth</c>"] Incremental order book changes
    /// </summary>
    [Map("depth")]
    Depth,
    /// <summary>
    /// ["<c>kline</c>"] Candles from trades on Backpack
    /// </summary>
    [Map("kline")]
    Kline,
    /// <summary>
    /// ["<c>externalKline</c>"] External stock candles
    /// </summary>
    [Map("externalKline")]
    ExternalKline,
    /// <summary>
    /// ["<c>liquidation</c>"] Liquidation trades
    /// </summary>
    [Map("liquidation")]
    Liquidation,
    /// <summary>
    /// ["<c>markPrice</c>"] Mark price, index price and funding information
    /// </summary>
    [Map("markPrice")]
    MarkPrice,
    /// <summary>
    /// ["<c>ticker</c>"] Rolling 24-hour market statistics
    /// </summary>
    [Map("ticker")]
    Ticker,
    /// <summary>
    /// ["<c>externalTicker</c>"] External 24-hour market statistics
    /// </summary>
    [Map("externalTicker")]
    ExternalTicker,
    /// <summary>
    /// ["<c>stockPrice</c>"] Stock prices from the external provider
    /// </summary>
    [Map("stockPrice")]
    StockPrice,
    /// <summary>
    /// ["<c>stockIndicativeQuote</c>"] Indicative stock RFQ prices
    /// </summary>
    [Map("stockIndicativeQuote")]
    StockIndicativeQuote,
    /// <summary>
    /// ["<c>openInterest</c>"] Open interest in contracts
    /// </summary>
    [Map("openInterest")]
    OpenInterest,
    /// <summary>
    /// ["<c>trade</c>"] Public trades, including liquidations
    /// </summary>
    [Map("trade")]
    Trade,
    /// <summary>
    /// ["<c>balanceUpdate</c>"] Asset balance changed
    /// </summary>
    [Map("balanceUpdate")]
    BalanceUpdate,
    /// <summary>
    /// ["<c>fundingPayment</c>"] Funding payment settled
    /// </summary>
    [Map("fundingPayment")]
    FundingPayment,
    /// <summary>
    /// ["<c>orderAccepted</c>"] Order accepted
    /// </summary>
    [Map("orderAccepted")]
    OrderAccepted,
    /// <summary>
    /// ["<c>orderCancelled</c>"] Order canceled
    /// </summary>
    [Map("orderCancelled")]
    OrderCanceled,
    /// <summary>
    /// ["<c>orderExpired</c>"] Order expired
    /// </summary>
    [Map("orderExpired")]
    OrderExpired,
    /// <summary>
    /// ["<c>orderFill</c>"] Order traded
    /// </summary>
    [Map("orderFill")]
    OrderTrade,
    /// <summary>
    /// ["<c>orderModified</c>"] Order quantity adjusted
    /// </summary>
    [Map("orderModified")]
    OrderModified,
    /// <summary>
    /// ["<c>triggerPlaced</c>"] Trigger order placed
    /// </summary>
    [Map("triggerPlaced")]
    TriggerPlaced,
    /// <summary>
    /// ["<c>triggerFailed</c>"] Trigger failed
    /// </summary>
    [Map("triggerFailed")]
    TriggerFailed,
    /// <summary>
    /// ["<c>positionOpened</c>"] Position opened
    /// </summary>
    [Map("positionOpened")]
    PositionOpened,
    /// <summary>
    /// ["<c>positionAdjusted</c>"] Position adjusted
    /// </summary>
    [Map("positionAdjusted")]
    PositionAdjusted,
    /// <summary>
    /// ["<c>positionClosed</c>"] Position closed
    /// </summary>
    [Map("positionClosed")]
    PositionClosed,
    /// <summary>
    /// ["<c>rfqAccepted</c>"] Request for quote accepted
    /// </summary>
    [Map("rfqAccepted")]
    RfqAccepted,
    /// <summary>
    /// ["<c>rfqCandidate</c>"] New best quote
    /// </summary>
    [Map("rfqCandidate")]
    RfqCandidate,
    /// <summary>
    /// ["<c>rfqAcceptedBinding</c>"] Binding quote accepted
    /// </summary>
    [Map("rfqAcceptedBinding")]
    RfqAcceptedBinding,
    /// <summary>
    /// ["<c>rfqCancelRequested</c>"] Cancellation requested
    /// </summary>
    [Map("rfqCancelRequested")]
    RfqCancelRequested,
    /// <summary>
    /// ["<c>rfqFilled</c>"] Request traded
    /// </summary>
    [Map("rfqFilled")]
    RfqFilled,
    /// <summary>
    /// ["<c>rfqCancelled</c>"] Request canceled
    /// </summary>
    [Map("rfqCancelled")]
    RfqCanceled,
    /// <summary>
    /// ["<c>quoteAccepted</c>"] Quote accepted
    /// </summary>
    [Map("quoteAccepted")]
    QuoteAccepted,
    /// <summary>
    /// ["<c>quoteCancelled</c>"] Quote canceled
    /// </summary>
    [Map("quoteCancelled")]
    QuoteCanceled,
    /// <summary>
    /// ["<c>rfqActive</c>"] Request open for quotes
    /// </summary>
    [Map("rfqActive")]
    RfqActive
}
