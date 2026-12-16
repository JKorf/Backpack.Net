using Backpack.Net.Enums;
using CryptoExchange.Net.Objects;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using CryptoExchange.Net.Objects.Sockets;
using Backpack.Net.Objects.Models;
using CryptoExchange.Net.Interfaces.Clients;

namespace Backpack.Net.Interfaces.Clients.ExchangeApi
{
    /// <summary>
    /// Backpack Exchange streams
    /// </summary>
    public interface IBackpackSocketClientExchangeApi : ISocketApiClient<BackpackCredentials>, IDisposable
    {
        /// <summary>
        /// Subscribe to best bid and ask updates for a symbol
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.backpack.exchange/#tag/Streams/Public/Book-ticker" /><br />
        /// Stream:<br />
        /// bookTicker.&lt;symbol&gt;<br />
        /// </para>
        /// </summary>
        /// <param name="symbol">Symbol to subscribe to</param>
        /// <param name="onMessage">Handler for each book ticker update</param>
        /// <param name="ct">Cancellation token for closing the subscription</param>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToBookTickerUpdatesAsync(string symbol, Action<DataEvent<BackpackBookTicker>> onMessage, CancellationToken ct = default);

        /// <summary>
        /// Subscribe to best bid and ask updates for up to 1000 symbols
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.backpack.exchange/#tag/Streams/Public/Book-ticker" /><br />
        /// Stream:<br />
        /// bookTicker.&lt;symbol&gt;<br />
        /// </para>
        /// </summary>
        /// <param name="symbols">Symbols to subscribe to</param>
        /// <param name="onMessage">Handler for each book ticker update</param>
        /// <param name="ct">Cancellation token for closing the subscription</param>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToBookTickerUpdatesAsync(IEnumerable<string> symbols, Action<DataEvent<BackpackBookTicker>> onMessage, CancellationToken ct = default);

        /// <summary>
        /// Subscribe to incremental order book changes for a symbol
        /// <para>Start with a REST snapshot. Reload it if the next first update ID is not the previous last ID plus one.</para>
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.backpack.exchange/#tag/Streams/Public/Depth" /><br />
        /// Stream:<br />
        /// depth.[&lt;interval&gt;.]&lt;symbol&gt;<br />
        /// </para>
        /// </summary>
        /// <param name="symbol">Symbol to subscribe to</param>
        /// <param name="onMessage">Handler for each update</param>
        /// <param name="interval">Aggregation interval. Omit for real-time updates.</param>
        /// <param name="ct">Cancellation token for closing the subscription</param>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToOrderBookUpdatesAsync(string symbol, Action<DataEvent<BackpackOrderBookUpdate>> onMessage, DepthInterval? interval = null, CancellationToken ct = default);

        /// <summary>
        /// Subscribe to incremental order book changes for up to 1000 symbols
        /// <para>Start with a REST snapshot. Reload it if the next first update ID is not the previous last ID plus one.</para>
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.backpack.exchange/#tag/Streams/Public/Depth" /><br />
        /// Stream:<br />
        /// depth.[&lt;interval&gt;.]&lt;symbol&gt;<br />
        /// </para>
        /// </summary>
        /// <param name="symbols">Symbols to subscribe to</param>
        /// <param name="onMessage">Handler for each update</param>
        /// <param name="interval">Aggregation interval. Omit for real-time updates.</param>
        /// <param name="ct">Cancellation token for closing the subscription</param>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToOrderBookUpdatesAsync(IEnumerable<string> symbols, Action<DataEvent<BackpackOrderBookUpdate>> onMessage, DepthInterval? interval = null, CancellationToken ct = default);

        /// <summary>
        /// Subscribe to candles from trades on Backpack for a symbol
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.backpack.exchange/#tag/Streams/Public/K-line" /><br />
        /// Stream:<br />
        /// kline.&lt;interval&gt;.&lt;symbol&gt;<br />
        /// </para>
        /// </summary>
        /// <param name="symbol">Symbol to subscribe to</param>
        /// <param name="interval">Candle interval</param>
        /// <param name="onMessage">Handler for each update</param>
        /// <param name="ct">Cancellation token for closing the subscription</param>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToKlineUpdatesAsync(string symbol, KlineInterval interval, Action<DataEvent<BackpackKlineUpdate>> onMessage, CancellationToken ct = default);

        /// <summary>
        /// Subscribe to candles from trades on Backpack for up to 1000 symbols
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.backpack.exchange/#tag/Streams/Public/K-line" /><br />
        /// Stream:<br />
        /// kline.&lt;interval&gt;.&lt;symbol&gt;<br />
        /// </para>
        /// </summary>
        /// <param name="symbols">Symbols to subscribe to</param>
        /// <param name="interval">Candle interval</param>
        /// <param name="onMessage">Handler for each update</param>
        /// <param name="ct">Cancellation token for closing the subscription</param>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToKlineUpdatesAsync(IEnumerable<string> symbols, KlineInterval interval, Action<DataEvent<BackpackKlineUpdate>> onMessage, CancellationToken ct = default);

        /// <summary>
        /// Subscribe to external stock candles for a symbol
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.backpack.exchange/#tag/Streams/Public/K-line" /><br />
        /// Stream:<br />
        /// externalKline.&lt;interval&gt;.&lt;symbol&gt;<br />
        /// </para>
        /// </summary>
        /// <param name="symbol">Symbol such as AAPL.US_USDC</param>
        /// <param name="interval">Candle interval. One-second candles are unavailable for external prices</param>
        /// <param name="onMessage">Handler for each update</param>
        /// <param name="ct">Cancellation token for closing the subscription</param>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToExternalKlineUpdatesAsync(string symbol, KlineInterval interval, Action<DataEvent<BackpackKlineUpdate>> onMessage, CancellationToken ct = default);

        /// <summary>
        /// Subscribe to external stock candles for up to 1000 symbols
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.backpack.exchange/#tag/Streams/Public/K-line" /><br />
        /// Stream:<br />
        /// externalKline.&lt;interval&gt;.&lt;symbol&gt;<br />
        /// </para>
        /// </summary>
        /// <param name="symbols">Symbols such as AAPL.US_USDC</param>
        /// <param name="interval">Candle interval. One-second candles are unavailable for external prices</param>
        /// <param name="onMessage">Handler for each update</param>
        /// <param name="ct">Cancellation token for closing the subscription</param>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToExternalKlineUpdatesAsync(IEnumerable<string> symbols, KlineInterval interval, Action<DataEvent<BackpackKlineUpdate>> onMessage, CancellationToken ct = default);

        /// <summary>
        /// Subscribe to liquidation trades for a symbol
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.backpack.exchange/#tag/Streams/Public/Liquidation" /><br />
        /// Stream:<br />
        /// liquidation.&lt;symbol&gt;<br />
        /// </para>
        /// </summary>
        /// <param name="symbol">Symbol to subscribe to</param>
        /// <param name="onMessage">Handler for each update</param>
        /// <param name="ct">Cancellation token for closing the subscription</param>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToLiquidationUpdatesAsync(string symbol, Action<DataEvent<BackpackLiquidation>> onMessage, CancellationToken ct = default);

        /// <summary>
        /// Subscribe to liquidation trades for up to 1000 symbols
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.backpack.exchange/#tag/Streams/Public/Liquidation" /><br />
        /// Stream:<br />
        /// liquidation.&lt;symbol&gt;<br />
        /// </para>
        /// </summary>
        /// <param name="symbols">Symbols to subscribe to</param>
        /// <param name="onMessage">Handler for each update</param>
        /// <param name="ct">Cancellation token for closing the subscription</param>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToLiquidationUpdatesAsync(IEnumerable<string> symbols, Action<DataEvent<BackpackLiquidation>> onMessage, CancellationToken ct = default);

        /// <summary>
        /// Subscribe to mark price, index price and funding information for a symbol
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.backpack.exchange/#tag/Streams/Public/Mark-price" /><br />
        /// Stream:<br />
        /// markPrice.&lt;symbol&gt;<br />
        /// </para>
        /// </summary>
        /// <param name="symbol">Symbol to subscribe to</param>
        /// <param name="onMessage">Handler for each update</param>
        /// <param name="ct">Cancellation token for closing the subscription</param>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToMarkPriceUpdatesAsync(string symbol, Action<DataEvent<BackpackMarkPriceUpdate>> onMessage, CancellationToken ct = default);

        /// <summary>
        /// Subscribe to mark price, index price and funding information for up to 1000 symbols
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.backpack.exchange/#tag/Streams/Public/Mark-price" /><br />
        /// Stream:<br />
        /// markPrice.&lt;symbol&gt;<br />
        /// </para>
        /// </summary>
        /// <param name="symbols">Symbols to subscribe to</param>
        /// <param name="onMessage">Handler for each update</param>
        /// <param name="ct">Cancellation token for closing the subscription</param>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToMarkPriceUpdatesAsync(IEnumerable<string> symbols, Action<DataEvent<BackpackMarkPriceUpdate>> onMessage, CancellationToken ct = default);

        /// <summary>
        /// Subscribe to rolling 24-hour market statistics for a symbol
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.backpack.exchange/#tag/Streams/Public/Ticker" /><br />
        /// Stream:<br />
        /// ticker.&lt;symbol&gt;<br />
        /// </para>
        /// </summary>
        /// <param name="symbol">Symbol to subscribe to</param>
        /// <param name="onMessage">Handler for each update</param>
        /// <param name="ct">Cancellation token for closing the subscription</param>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToTickerUpdatesAsync(string symbol, Action<DataEvent<BackpackTickerUpdate>> onMessage, CancellationToken ct = default);

        /// <summary>
        /// Subscribe to rolling 24-hour market statistics for up to 1000 symbols
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.backpack.exchange/#tag/Streams/Public/Ticker" /><br />
        /// Stream:<br />
        /// ticker.&lt;symbol&gt;<br />
        /// </para>
        /// </summary>
        /// <param name="symbols">Symbols to subscribe to</param>
        /// <param name="onMessage">Handler for each update</param>
        /// <param name="ct">Cancellation token for closing the subscription</param>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToTickerUpdatesAsync(IEnumerable<string> symbols, Action<DataEvent<BackpackTickerUpdate>> onMessage, CancellationToken ct = default);

        /// <summary>
        /// Subscribe to external 24-hour market statistics for a symbol
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.backpack.exchange/#tag/Streams/Public/External-ticker" /><br />
        /// Stream:<br />
        /// externalTicker.&lt;symbol&gt;<br />
        /// </para>
        /// </summary>
        /// <param name="symbol">Symbol such as AAPL.US_USDC</param>
        /// <param name="onMessage">Handler for each update</param>
        /// <param name="ct">Cancellation token for closing the subscription</param>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToExternalTickerUpdatesAsync(string symbol, Action<DataEvent<BackpackTickerUpdate>> onMessage, CancellationToken ct = default);

        /// <summary>
        /// Subscribe to external 24-hour market statistics for up to 1000 symbols
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.backpack.exchange/#tag/Streams/Public/External-ticker" /><br />
        /// Stream:<br />
        /// externalTicker.&lt;symbol&gt;<br />
        /// </para>
        /// </summary>
        /// <param name="symbols">Symbols such as AAPL.US_USDC</param>
        /// <param name="onMessage">Handler for each update</param>
        /// <param name="ct">Cancellation token for closing the subscription</param>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToExternalTickerUpdatesAsync(IEnumerable<string> symbols, Action<DataEvent<BackpackTickerUpdate>> onMessage, CancellationToken ct = default);

        /// <summary>
        /// Subscribe to stock prices from the external provider for a symbol
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.backpack.exchange/#tag/Streams/Public/Stock-price" /><br />
        /// Stream:<br />
        /// stockPrice.&lt;ticker&gt;<br />
        /// </para>
        /// </summary>
        /// <param name="symbol">Stock ticker, for example AAPL, BRK.B or 0700.HK</param>
        /// <param name="onMessage">Handler for each update</param>
        /// <param name="ct">Cancellation token for closing the subscription</param>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToStockPriceUpdatesAsync(string symbol, Action<DataEvent<BackpackStockPrice>> onMessage, CancellationToken ct = default);

        /// <summary>
        /// Subscribe to stock prices from the external provider for up to 1000 symbols
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.backpack.exchange/#tag/Streams/Public/Stock-price" /><br />
        /// Stream:<br />
        /// stockPrice.&lt;ticker&gt;<br />
        /// </para>
        /// </summary>
        /// <param name="symbols">Stock tickers, for example AAPL, BRK.B or 0700.HK</param>
        /// <param name="onMessage">Handler for each update</param>
        /// <param name="ct">Cancellation token for closing the subscription</param>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToStockPriceUpdatesAsync(IEnumerable<string> symbols, Action<DataEvent<BackpackStockPrice>> onMessage, CancellationToken ct = default);

        /// <summary>
        /// Subscribe to indicative stock RFQ prices for a symbol
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.backpack.exchange/#tag/Streams/Public/Stock-indicative-quote" /><br />
        /// Stream:<br />
        /// stockIndicativeQuote.&lt;ticker&gt;<br />
        /// </para>
        /// </summary>
        /// <param name="symbol">Stock ticker, for example AAPL, BRK.B or 0700.HK</param>
        /// <param name="onMessage">Handler for each update</param>
        /// <param name="ct">Cancellation token for closing the subscription</param>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToStockIndicativeQuoteUpdatesAsync(string symbol, Action<DataEvent<BackpackStockIndicativeQuoteUpdate>> onMessage, CancellationToken ct = default);

        /// <summary>
        /// Subscribe to indicative stock RFQ prices for up to 1000 symbols
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.backpack.exchange/#tag/Streams/Public/Stock-indicative-quote" /><br />
        /// Stream:<br />
        /// stockIndicativeQuote.&lt;ticker&gt;<br />
        /// </para>
        /// </summary>
        /// <param name="symbols">Stock tickers, for example AAPL, BRK.B or 0700.HK</param>
        /// <param name="onMessage">Handler for each update</param>
        /// <param name="ct">Cancellation token for closing the subscription</param>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToStockIndicativeQuoteUpdatesAsync(IEnumerable<string> symbols, Action<DataEvent<BackpackStockIndicativeQuoteUpdate>> onMessage, CancellationToken ct = default);

        /// <summary>
        /// Subscribe to open interest in contracts for a symbol
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.backpack.exchange/#tag/Streams/Public/Open-interest" /><br />
        /// Stream:<br />
        /// openInterest.&lt;symbol&gt;<br />
        /// </para>
        /// </summary>
        /// <param name="symbol">Symbol to subscribe to</param>
        /// <param name="onMessage">Handler for each update</param>
        /// <param name="ct">Cancellation token for closing the subscription</param>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToOpenInterestUpdatesAsync(string symbol, Action<DataEvent<BackpackOpenInterestUpdate>> onMessage, CancellationToken ct = default);

        /// <summary>
        /// Subscribe to open interest in contracts for up to 1000 symbols
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.backpack.exchange/#tag/Streams/Public/Open-interest" /><br />
        /// Stream:<br />
        /// openInterest.&lt;symbol&gt;<br />
        /// </para>
        /// </summary>
        /// <param name="symbols">Symbols to subscribe to</param>
        /// <param name="onMessage">Handler for each update</param>
        /// <param name="ct">Cancellation token for closing the subscription</param>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToOpenInterestUpdatesAsync(IEnumerable<string> symbols, Action<DataEvent<BackpackOpenInterestUpdate>> onMessage, CancellationToken ct = default);

        /// <summary>
        /// Subscribe to public trades, including liquidations for a symbol
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.backpack.exchange/#tag/Streams/Public/Trade" /><br />
        /// Stream:<br />
        /// trade.&lt;symbol&gt;<br />
        /// </para>
        /// </summary>
        /// <param name="symbol">Symbol to subscribe to</param>
        /// <param name="onMessage">Handler for each update</param>
        /// <param name="ct">Cancellation token for closing the subscription</param>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToTradeUpdatesAsync(string symbol, Action<DataEvent<BackpackTradeUpdate>> onMessage, CancellationToken ct = default);

        /// <summary>
        /// Subscribe to public trades, including liquidations for up to 1000 symbols
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.backpack.exchange/#tag/Streams/Public/Trade" /><br />
        /// Stream:<br />
        /// trade.&lt;symbol&gt;<br />
        /// </para>
        /// </summary>
        /// <param name="symbols">Symbols to subscribe to</param>
        /// <param name="onMessage">Handler for each update</param>
        /// <param name="ct">Cancellation token for closing the subscription</param>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToTradeUpdatesAsync(IEnumerable<string> symbols, Action<DataEvent<BackpackTradeUpdate>> onMessage, CancellationToken ct = default);

        #region Private streams

        /// <summary>
        /// Subscribe to balance changes for all assets
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.backpack.exchange/#tag/Streams/Private/Balance-update" /><br />
        /// Stream:<br />
        /// account.balanceUpdate<br />
        /// </para>
        /// </summary>
        /// <param name="onMessage">Handler for each update</param>
        /// <param name="ct">Cancellation token for closing the subscription</param>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToBalanceUpdatesAsync(Action<DataEvent<BackpackBalanceUpdate>> onMessage, CancellationToken ct = default);

        /// <summary>
        /// Subscribe to funding payments for all symbols
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.backpack.exchange/#tag/Streams/Private/Funding-payment" /><br />
        /// Stream:<br />
        /// account.fundingPayment<br />
        /// </para>
        /// </summary>
        /// <param name="onMessage">Handler for each update</param>
        /// <param name="ct">Cancellation token for closing the subscription</param>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToFundingPaymentUpdatesAsync(Action<DataEvent<BackpackFundingPaymentUpdate>> onMessage, CancellationToken ct = default);

        /// <summary>
        /// Subscribe to funding payments for one symbol
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.backpack.exchange/#tag/Streams/Private/Funding-payment" /><br />
        /// Stream:<br />
        /// account.fundingPayment.&lt;symbol&gt;<br />
        /// </para>
        /// </summary>
        /// <param name="symbol">Symbol to subscribe to</param>
        /// <param name="onMessage">Handler for each update</param>
        /// <param name="ct">Cancellation token for closing the subscription</param>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToFundingPaymentUpdatesAsync(string symbol, Action<DataEvent<BackpackFundingPaymentUpdate>> onMessage, CancellationToken ct = default);

        /// <summary>
        /// Subscribe to funding payments for up to 1000 symbols
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.backpack.exchange/#tag/Streams/Private/Funding-payment" /><br />
        /// Stream:<br />
        /// account.fundingPayment.&lt;symbol&gt;<br />
        /// </para>
        /// </summary>
        /// <param name="symbols">Symbols to subscribe to</param>
        /// <param name="onMessage">Handler for each update</param>
        /// <param name="ct">Cancellation token for closing the subscription</param>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToFundingPaymentUpdatesAsync(IEnumerable<string> symbols, Action<DataEvent<BackpackFundingPaymentUpdate>> onMessage, CancellationToken ct = default);

        /// <summary>
        /// Subscribe to order updates and trades for all symbols
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.backpack.exchange/#tag/Streams/Private/Order-update" /><br />
        /// Stream:<br />
        /// account.orderUpdate<br />
        /// </para>
        /// </summary>
        /// <param name="onMessage">Handler for each update</param>
        /// <param name="ct">Cancellation token for closing the subscription</param>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToOrderUpdatesAsync(Action<DataEvent<BackpackOrderUpdate>> onMessage, CancellationToken ct = default);

        /// <summary>
        /// Subscribe to order updates and trades for one symbol
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.backpack.exchange/#tag/Streams/Private/Order-update" /><br />
        /// Stream:<br />
        /// account.orderUpdate.&lt;symbol&gt;<br />
        /// </para>
        /// </summary>
        /// <param name="symbol">Symbol to subscribe to</param>
        /// <param name="onMessage">Handler for each update</param>
        /// <param name="ct">Cancellation token for closing the subscription</param>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToOrderUpdatesAsync(string symbol, Action<DataEvent<BackpackOrderUpdate>> onMessage, CancellationToken ct = default);

        /// <summary>
        /// Subscribe to order updates and trades for up to 1000 symbols
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.backpack.exchange/#tag/Streams/Private/Order-update" /><br />
        /// Stream:<br />
        /// account.orderUpdate.&lt;symbol&gt;<br />
        /// </para>
        /// </summary>
        /// <param name="symbols">Symbols to subscribe to</param>
        /// <param name="onMessage">Handler for each update</param>
        /// <param name="ct">Cancellation token for closing the subscription</param>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToOrderUpdatesAsync(IEnumerable<string> symbols, Action<DataEvent<BackpackOrderUpdate>> onMessage, CancellationToken ct = default);

        /// <summary>
        /// Subscribe to open position snapshots and subsequent changes for all symbols
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.backpack.exchange/#tag/Streams/Private/Position-update" /><br />
        /// Stream:<br />
        /// account.positionUpdate<br />
        /// </para>
        /// </summary>
        /// <param name="onMessage">Handler for each update</param>
        /// <param name="ct">Cancellation token for closing the subscription</param>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToPositionUpdatesAsync(Action<DataEvent<BackpackPositionUpdate>> onMessage, CancellationToken ct = default);

        /// <summary>
        /// Subscribe to open position snapshots and subsequent changes for one symbol
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.backpack.exchange/#tag/Streams/Private/Position-update" /><br />
        /// Stream:<br />
        /// account.positionUpdate.&lt;symbol&gt;<br />
        /// </para>
        /// </summary>
        /// <param name="symbol">Symbol to subscribe to</param>
        /// <param name="onMessage">Handler for each update</param>
        /// <param name="ct">Cancellation token for closing the subscription</param>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToPositionUpdatesAsync(string symbol, Action<DataEvent<BackpackPositionUpdate>> onMessage, CancellationToken ct = default);

        /// <summary>
        /// Subscribe to open position snapshots and subsequent changes for up to 1000 symbols
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.backpack.exchange/#tag/Streams/Private/Position-update" /><br />
        /// Stream:<br />
        /// account.positionUpdate.&lt;symbol&gt;<br />
        /// </para>
        /// </summary>
        /// <param name="symbols">Symbols to subscribe to</param>
        /// <param name="onMessage">Handler for each update</param>
        /// <param name="ct">Cancellation token for closing the subscription</param>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToPositionUpdatesAsync(IEnumerable<string> symbols, Action<DataEvent<BackpackPositionUpdate>> onMessage, CancellationToken ct = default);

        /// <summary>
        /// Subscribe to RFQ and quote updates for all symbols
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.backpack.exchange/#tag/Streams/Private/RFQ-update" /><br />
        /// Stream:<br />
        /// account.rfqUpdate<br />
        /// </para>
        /// </summary>
        /// <param name="onMessage">Handler for each update</param>
        /// <param name="ct">Cancellation token for closing the subscription</param>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToRfqUpdatesAsync(Action<DataEvent<BackpackRfqUpdate>> onMessage, CancellationToken ct = default);

        /// <summary>
        /// Subscribe to RFQ and quote updates for one symbol. Symbol filters exclude updates for your own quotes
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.backpack.exchange/#tag/Streams/Private/RFQ-update" /><br />
        /// Stream:<br />
        /// account.rfqUpdate.&lt;symbol&gt;<br />
        /// </para>
        /// </summary>
        /// <param name="symbol">Symbol to subscribe to</param>
        /// <param name="onMessage">Handler for each update</param>
        /// <param name="ct">Cancellation token for closing the subscription</param>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToRfqUpdatesAsync(string symbol, Action<DataEvent<BackpackRfqUpdate>> onMessage, CancellationToken ct = default);

        /// <summary>
        /// Subscribe to RFQ and quote updates for up to 1000 symbols. Symbol filters exclude updates for your own quotes
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.backpack.exchange/#tag/Streams/Private/RFQ-update" /><br />
        /// Stream:<br />
        /// account.rfqUpdate.&lt;symbol&gt;<br />
        /// </para>
        /// </summary>
        /// <param name="symbols">Symbols to subscribe to</param>
        /// <param name="onMessage">Handler for each update</param>
        /// <param name="ct">Cancellation token for closing the subscription</param>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToRfqUpdatesAsync(IEnumerable<string> symbols, Action<DataEvent<BackpackRfqUpdate>> onMessage, CancellationToken ct = default);

        /// <summary>
        /// Subscribe to open requests for quote (requires quoting permission) for all symbols
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.backpack.exchange/#tag/Streams/Private/RFQ" /><br />
        /// Stream:<br />
        /// account.rfq<br />
        /// </para>
        /// </summary>
        /// <param name="onMessage">Handler for each update</param>
        /// <param name="ct">Cancellation token for closing the subscription</param>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToActiveRfqUpdatesAsync(Action<DataEvent<BackpackRfqUpdate>> onMessage, CancellationToken ct = default);

        /// <summary>
        /// Subscribe to open requests for quote (requires quoting permission) for one symbol
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.backpack.exchange/#tag/Streams/Private/RFQ" /><br />
        /// Stream:<br />
        /// account.rfq.&lt;symbol&gt;<br />
        /// </para>
        /// </summary>
        /// <param name="symbol">Symbol to subscribe to</param>
        /// <param name="onMessage">Handler for each update</param>
        /// <param name="ct">Cancellation token for closing the subscription</param>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToActiveRfqUpdatesAsync(string symbol, Action<DataEvent<BackpackRfqUpdate>> onMessage, CancellationToken ct = default);

        /// <summary>
        /// Subscribe to open requests for quote (requires quoting permission) for up to 1000 symbols
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.backpack.exchange/#tag/Streams/Private/RFQ" /><br />
        /// Stream:<br />
        /// account.rfq.&lt;symbol&gt;<br />
        /// </para>
        /// </summary>
        /// <param name="symbols">Symbols to subscribe to</param>
        /// <param name="onMessage">Handler for each update</param>
        /// <param name="ct">Cancellation token for closing the subscription</param>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToActiveRfqUpdatesAsync(IEnumerable<string> symbols, Action<DataEvent<BackpackRfqUpdate>> onMessage, CancellationToken ct = default);

        #endregion

        /// <summary>
        /// [V2] Gets the aggregate Shared API interface. Shared APIs provide a common,
        /// exchange-independent contract for accessing functionality across different
        /// exchange client libraries.
        /// </summary>
        public IBackpackSocketClientExchangeSharedApi SharedApi { get; }
    }
}
