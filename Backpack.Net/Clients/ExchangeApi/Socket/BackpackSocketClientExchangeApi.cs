using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.WebSockets;
using System.Threading;
using System.Threading.Tasks;
using CryptoExchange.Net.Clients;
using CryptoExchange.Net.Converters.MessageParsing.DynamicConverters;
using CryptoExchange.Net.Converters.SystemTextJson;
using CryptoExchange.Net.Interfaces;
using CryptoExchange.Net.Objects;
using CryptoExchange.Net.Objects.Errors;
using CryptoExchange.Net.Objects.Sockets;
using CryptoExchange.Net.SharedApis;
using Microsoft.Extensions.Logging;
using Backpack.Net.Clients.MessageHandlers;
using Backpack.Net.Enums;
using Backpack.Net.Interfaces.Clients.ExchangeApi;
using Backpack.Net.Objects.Models;
using Backpack.Net.Objects.Options;
using Backpack.Net.Objects.Sockets;
using Backpack.Net.Objects.Sockets.Subscriptions;

namespace Backpack.Net.Clients.ExchangeApi
{
    /// <summary>
    /// Client providing access to the Backpack Exchange websocket Api
    /// </summary>
    internal partial class BackpackSocketClientExchangeApi : SocketApiClient<BackpackEnvironment, BackpackAuthenticationProvider, BackpackCredentials>, IBackpackSocketClientExchangeApi
    {
        #region fields
        internal const int MaxStreamsPerRequest = 1000;
        private readonly Lazy<BackpackSocketClientExchangeSharedApi> _sharedApi;

        protected override ErrorMapping ErrorMapping => BackpackErrors.Errors;
        #endregion

        #region constructor/destructor

        /// <summary>
        /// ctor
        /// </summary>
        internal BackpackSocketClientExchangeApi(ILoggerFactory? loggerFactory, BackpackSocketOptions options) :
            base(loggerFactory, BackpackExchange.Metadata.Id, options.Environment.SocketClientAddress!, options, options.ExchangeOptions)
        {
            _sharedApi = new(() => new BackpackSocketClientExchangeSharedApi(this));
        }
        #endregion

        /// <inheritdoc />
        protected override IMessageSerializer CreateSerializer() => new SystemTextJsonMessageSerializer(BackpackExchange._serializerContext);
        /// <inheritdoc />
        public override ISocketMessageHandler CreateMessageConverter(WebSocketMessageType messageType) => new BackpackSocketMessageHandler();

        /// <inheritdoc />
        protected override BackpackAuthenticationProvider CreateAuthenticationProvider(BackpackCredentials credentials)
            => new BackpackAuthenticationProvider(credentials);

        /// <inheritdoc />
        public IBackpackSocketClientExchangeSharedApi SharedApi => _sharedApi.Value;

        /// <inheritdoc />
        public Task<WebSocketResult<UpdateSubscription>> SubscribeToBookTickerUpdatesAsync(string symbol, Action<DataEvent<BackpackBookTicker>> onMessage, CancellationToken ct = default)
            => SubscribeToBookTickerUpdatesAsync([symbol], onMessage, ct);

        /// <inheritdoc />
        public Task<WebSocketResult<UpdateSubscription>> SubscribeToBookTickerUpdatesAsync(IEnumerable<string> symbols, Action<DataEvent<BackpackBookTicker>> onMessage, CancellationToken ct = default)
            => SubscribeToStreamAsync("bookTicker", symbols, onMessage, ct, x => x.UpdateId);

        /// <inheritdoc />
        public Task<WebSocketResult<UpdateSubscription>> SubscribeToOrderBookUpdatesAsync(string symbol, Action<DataEvent<BackpackOrderBookUpdate>> onMessage, DepthInterval? interval = null, CancellationToken ct = default)
            => SubscribeToOrderBookUpdatesAsync([symbol], onMessage, interval, ct);

        /// <inheritdoc />
        public Task<WebSocketResult<UpdateSubscription>> SubscribeToOrderBookUpdatesAsync(IEnumerable<string> symbols, Action<DataEvent<BackpackOrderBookUpdate>> onMessage, DepthInterval? interval = null, CancellationToken ct = default)
            => SubscribeToStreamAsync(interval == null ? "depth" : "depth." + EnumConverter.GetString(interval.Value), symbols, onMessage, ct, x => x.LastUpdateId);

        /// <inheritdoc />
        public Task<WebSocketResult<UpdateSubscription>> SubscribeToKlineUpdatesAsync(string symbol, KlineInterval interval, Action<DataEvent<BackpackKlineUpdate>> onMessage, CancellationToken ct = default)
            => SubscribeToKlineUpdatesAsync([symbol], interval, onMessage, ct);

        /// <inheritdoc />
        public Task<WebSocketResult<UpdateSubscription>> SubscribeToKlineUpdatesAsync(IEnumerable<string> symbols, KlineInterval interval, Action<DataEvent<BackpackKlineUpdate>> onMessage, CancellationToken ct = default)
            => SubscribeToStreamAsync("kline." + EnumConverter.GetString(interval), symbols, onMessage, ct);

        /// <inheritdoc />
        public Task<WebSocketResult<UpdateSubscription>> SubscribeToExternalKlineUpdatesAsync(string symbol, KlineInterval interval, Action<DataEvent<BackpackKlineUpdate>> onMessage, CancellationToken ct = default)
            => SubscribeToExternalKlineUpdatesAsync([symbol], interval, onMessage, ct);

        /// <inheritdoc />
        public Task<WebSocketResult<UpdateSubscription>> SubscribeToExternalKlineUpdatesAsync(IEnumerable<string> symbols, KlineInterval interval, Action<DataEvent<BackpackKlineUpdate>> onMessage, CancellationToken ct = default)
        {
            if (interval == KlineInterval.OneSecond)
                return Task.FromResult(WebSocketResult.Fail<UpdateSubscription>(Exchange, ArgumentError.Invalid(nameof(interval), "External candles do not support one-second intervals")));

            return SubscribeToStreamAsync("externalKline." + EnumConverter.GetString(interval), symbols, onMessage, ct);
        }

        /// <inheritdoc />
        public Task<WebSocketResult<UpdateSubscription>> SubscribeToLiquidationUpdatesAsync(string symbol, Action<DataEvent<BackpackLiquidation>> onMessage, CancellationToken ct = default)
            => SubscribeToLiquidationUpdatesAsync([symbol], onMessage, ct);

        /// <inheritdoc />
        public Task<WebSocketResult<UpdateSubscription>> SubscribeToLiquidationUpdatesAsync(IEnumerable<string> symbols, Action<DataEvent<BackpackLiquidation>> onMessage, CancellationToken ct = default)
            => SubscribeToStreamAsync("liquidation", symbols, onMessage, ct);

        /// <inheritdoc />
        public Task<WebSocketResult<UpdateSubscription>> SubscribeToMarkPriceUpdatesAsync(string symbol, Action<DataEvent<BackpackMarkPriceUpdate>> onMessage, CancellationToken ct = default)
            => SubscribeToMarkPriceUpdatesAsync([symbol], onMessage, ct);

        /// <inheritdoc />
        public Task<WebSocketResult<UpdateSubscription>> SubscribeToMarkPriceUpdatesAsync(IEnumerable<string> symbols, Action<DataEvent<BackpackMarkPriceUpdate>> onMessage, CancellationToken ct = default)
            => SubscribeToStreamAsync("markPrice", symbols, onMessage, ct);

        /// <inheritdoc />
        public Task<WebSocketResult<UpdateSubscription>> SubscribeToTickerUpdatesAsync(string symbol, Action<DataEvent<BackpackTickerUpdate>> onMessage, CancellationToken ct = default)
            => SubscribeToTickerUpdatesAsync([symbol], onMessage, ct);

        /// <inheritdoc />
        public Task<WebSocketResult<UpdateSubscription>> SubscribeToTickerUpdatesAsync(IEnumerable<string> symbols, Action<DataEvent<BackpackTickerUpdate>> onMessage, CancellationToken ct = default)
            => SubscribeToStreamAsync("ticker", symbols, onMessage, ct);

        /// <inheritdoc />
        public Task<WebSocketResult<UpdateSubscription>> SubscribeToExternalTickerUpdatesAsync(string symbol, Action<DataEvent<BackpackTickerUpdate>> onMessage, CancellationToken ct = default)
            => SubscribeToExternalTickerUpdatesAsync([symbol], onMessage, ct);

        /// <inheritdoc />
        public Task<WebSocketResult<UpdateSubscription>> SubscribeToExternalTickerUpdatesAsync(IEnumerable<string> symbols, Action<DataEvent<BackpackTickerUpdate>> onMessage, CancellationToken ct = default)
            => SubscribeToStreamAsync("externalTicker", symbols, onMessage, ct);

        /// <inheritdoc />
        public Task<WebSocketResult<UpdateSubscription>> SubscribeToStockPriceUpdatesAsync(string symbol, Action<DataEvent<BackpackStockPrice>> onMessage, CancellationToken ct = default)
            => SubscribeToStockPriceUpdatesAsync([symbol], onMessage, ct);

        /// <inheritdoc />
        public Task<WebSocketResult<UpdateSubscription>> SubscribeToStockPriceUpdatesAsync(IEnumerable<string> symbols, Action<DataEvent<BackpackStockPrice>> onMessage, CancellationToken ct = default)
            => SubscribeToStreamAsync("stockPrice", symbols, onMessage, ct);

        /// <inheritdoc />
        public Task<WebSocketResult<UpdateSubscription>> SubscribeToStockIndicativeQuoteUpdatesAsync(string symbol, Action<DataEvent<BackpackStockIndicativeQuoteUpdate>> onMessage, CancellationToken ct = default)
            => SubscribeToStockIndicativeQuoteUpdatesAsync([symbol], onMessage, ct);

        /// <inheritdoc />
        public Task<WebSocketResult<UpdateSubscription>> SubscribeToStockIndicativeQuoteUpdatesAsync(IEnumerable<string> symbols, Action<DataEvent<BackpackStockIndicativeQuoteUpdate>> onMessage, CancellationToken ct = default)
            => SubscribeToStreamAsync("stockIndicativeQuote", symbols, onMessage, ct);

        /// <inheritdoc />
        public Task<WebSocketResult<UpdateSubscription>> SubscribeToOpenInterestUpdatesAsync(string symbol, Action<DataEvent<BackpackOpenInterestUpdate>> onMessage, CancellationToken ct = default)
            => SubscribeToOpenInterestUpdatesAsync([symbol], onMessage, ct);

        /// <inheritdoc />
        public Task<WebSocketResult<UpdateSubscription>> SubscribeToOpenInterestUpdatesAsync(IEnumerable<string> symbols, Action<DataEvent<BackpackOpenInterestUpdate>> onMessage, CancellationToken ct = default)
            => SubscribeToStreamAsync("openInterest", symbols, onMessage, ct);

        /// <inheritdoc />
        public Task<WebSocketResult<UpdateSubscription>> SubscribeToTradeUpdatesAsync(string symbol, Action<DataEvent<BackpackTradeUpdate>> onMessage, CancellationToken ct = default)
            => SubscribeToTradeUpdatesAsync([symbol], onMessage, ct);

        /// <inheritdoc />
        public Task<WebSocketResult<UpdateSubscription>> SubscribeToTradeUpdatesAsync(IEnumerable<string> symbols, Action<DataEvent<BackpackTradeUpdate>> onMessage, CancellationToken ct = default)
            => SubscribeToStreamAsync("trade", symbols, onMessage, ct, x => x.Id);

        #region Private streams

        /// <inheritdoc />
        public Task<WebSocketResult<UpdateSubscription>> SubscribeToBalanceUpdatesAsync(Action<DataEvent<BackpackBalanceUpdate>> onMessage, CancellationToken ct = default)
            => SubscribeToStreamAsync("account.balanceUpdate", null, onMessage, ct, authenticated: true);

        /// <inheritdoc />
        public Task<WebSocketResult<UpdateSubscription>> SubscribeToFundingPaymentUpdatesAsync(Action<DataEvent<BackpackFundingPaymentUpdate>> onMessage, CancellationToken ct = default)
            => SubscribeToStreamAsync("account.fundingPayment", null, onMessage, ct, authenticated: true);

        /// <inheritdoc />
        public Task<WebSocketResult<UpdateSubscription>> SubscribeToFundingPaymentUpdatesAsync(string symbol, Action<DataEvent<BackpackFundingPaymentUpdate>> onMessage, CancellationToken ct = default)
            => SubscribeToStreamAsync("account.fundingPayment", [symbol], onMessage, ct, authenticated: true);

        /// <inheritdoc />
        public Task<WebSocketResult<UpdateSubscription>> SubscribeToFundingPaymentUpdatesAsync(IEnumerable<string> symbols, Action<DataEvent<BackpackFundingPaymentUpdate>> onMessage, CancellationToken ct = default)
            => SubscribeToStreamAsync("account.fundingPayment", symbols, onMessage, ct, authenticated: true);

        /// <inheritdoc />
        public Task<WebSocketResult<UpdateSubscription>> SubscribeToOrderUpdatesAsync(Action<DataEvent<BackpackOrderUpdate>> onMessage, CancellationToken ct = default)
            => SubscribeToStreamAsync("account.orderUpdate", null, onMessage, ct, authenticated: true);

        /// <inheritdoc />
        public Task<WebSocketResult<UpdateSubscription>> SubscribeToOrderUpdatesAsync(string symbol, Action<DataEvent<BackpackOrderUpdate>> onMessage, CancellationToken ct = default)
            => SubscribeToStreamAsync("account.orderUpdate", [symbol], onMessage, ct, authenticated: true);

        /// <inheritdoc />
        public Task<WebSocketResult<UpdateSubscription>> SubscribeToOrderUpdatesAsync(IEnumerable<string> symbols, Action<DataEvent<BackpackOrderUpdate>> onMessage, CancellationToken ct = default)
            => SubscribeToStreamAsync("account.orderUpdate", symbols, onMessage, ct, authenticated: true);

        /// <inheritdoc />
        public Task<WebSocketResult<UpdateSubscription>> SubscribeToPositionUpdatesAsync(Action<DataEvent<BackpackPositionUpdate>> onMessage, CancellationToken ct = default)
            => SubscribeToStreamAsync("account.positionUpdate", null, onMessage, ct, authenticated: true);

        /// <inheritdoc />
        public Task<WebSocketResult<UpdateSubscription>> SubscribeToPositionUpdatesAsync(string symbol, Action<DataEvent<BackpackPositionUpdate>> onMessage, CancellationToken ct = default)
            => SubscribeToStreamAsync("account.positionUpdate", [symbol], onMessage, ct, authenticated: true);

        /// <inheritdoc />
        public Task<WebSocketResult<UpdateSubscription>> SubscribeToPositionUpdatesAsync(IEnumerable<string> symbols, Action<DataEvent<BackpackPositionUpdate>> onMessage, CancellationToken ct = default)
            => SubscribeToStreamAsync("account.positionUpdate", symbols, onMessage, ct, authenticated: true);

        /// <inheritdoc />
        public Task<WebSocketResult<UpdateSubscription>> SubscribeToRfqUpdatesAsync(Action<DataEvent<BackpackRfqUpdate>> onMessage, CancellationToken ct = default)
            => SubscribeToStreamAsync("account.rfqUpdate", null, onMessage, ct, authenticated: true);

        /// <inheritdoc />
        public Task<WebSocketResult<UpdateSubscription>> SubscribeToRfqUpdatesAsync(string symbol, Action<DataEvent<BackpackRfqUpdate>> onMessage, CancellationToken ct = default)
            => SubscribeToStreamAsync("account.rfqUpdate", [symbol], onMessage, ct, authenticated: true);

        /// <inheritdoc />
        public Task<WebSocketResult<UpdateSubscription>> SubscribeToRfqUpdatesAsync(IEnumerable<string> symbols, Action<DataEvent<BackpackRfqUpdate>> onMessage, CancellationToken ct = default)
            => SubscribeToStreamAsync("account.rfqUpdate", symbols, onMessage, ct, authenticated: true);

        /// <inheritdoc />
        public Task<WebSocketResult<UpdateSubscription>> SubscribeToActiveRfqUpdatesAsync(Action<DataEvent<BackpackRfqUpdate>> onMessage, CancellationToken ct = default)
            => SubscribeToStreamAsync("account.rfq", null, onMessage, ct, authenticated: true);

        /// <inheritdoc />
        public Task<WebSocketResult<UpdateSubscription>> SubscribeToActiveRfqUpdatesAsync(string symbol, Action<DataEvent<BackpackRfqUpdate>> onMessage, CancellationToken ct = default)
            => SubscribeToStreamAsync("account.rfq", [symbol], onMessage, ct, authenticated: true);

        /// <inheritdoc />
        public Task<WebSocketResult<UpdateSubscription>> SubscribeToActiveRfqUpdatesAsync(IEnumerable<string> symbols, Action<DataEvent<BackpackRfqUpdate>> onMessage, CancellationToken ct = default)
            => SubscribeToStreamAsync("account.rfq", symbols, onMessage, ct, authenticated: true);

        #endregion

        private async Task<WebSocketResult<UpdateSubscription>> SubscribeToStreamAsync<T>(
            string stream, IEnumerable<string>? symbols, Action<DataEvent<T>> onMessage, CancellationToken ct,
            Func<T, long>? sequence = null, bool authenticated = false) where T : IBackpackStreamEvent
        {
#if !NET8_0_OR_GREATER
            if (authenticated)
                throw new PlatformNotSupportedException(BackpackAuthenticationProvider._unsupportedMessage);
#endif
            string[] topics;
            if (symbols == null && authenticated)
            {
                topics = [stream];
            }
            else
            {
                if (symbols == null)
                    return WebSocketResult.Fail<UpdateSubscription>(Exchange, ArgumentError.Invalid(nameof(symbols), "Specify at least one symbol"));

                var names = symbols.Take(MaxStreamsPerRequest + 1).ToArray();
                if (names.Length == 0 || names.Length > MaxStreamsPerRequest || names.Any(string.IsNullOrWhiteSpace))
                    return WebSocketResult.Fail<UpdateSubscription>(Exchange, ArgumentError.Invalid(nameof(symbols), "Specify 1 to 1000 non-empty symbols"));

                topics = names.Distinct().Select(symbol => stream + "." + symbol).ToArray();
            }

            var subscription = new BackpackSubscription<BackpackSocketMessage<T>>(_logger, topics, authenticated, (receiveTime, originalData, message) =>
            {
                var data = message.Data;
                // Stock feeds carry a provider timestamp rather than the WebSocket server clock.
                if (data is not BackpackStockPrice && data is not BackpackStockIndicativeQuoteUpdate)
                    UpdateTimeOffset(data.EventTime);

                onMessage(new DataEvent<T>(Exchange, data, receiveTime, originalData)
                    .WithUpdateType(data is BackpackPositionUpdate { EventType: null } ? SocketUpdateType.Snapshot : SocketUpdateType.Update)
                    .WithStreamId(message.Stream)
                    .WithSymbol(data.Symbol)
                    .WithSequenceNumber(sequence?.Invoke(data))
                    .WithDataTimestamp(data.EventTime, GetTimeOffset()));
            });

            return await SubscribeAsync(subscription, ct).ConfigureAwait(false);
        }

        /// <inheritdoc />
        public override string FormatSymbol(string baseAsset, string quoteAsset, TradingMode tradingMode, DateTime? deliverDate = null)
            => BackpackExchange.FormatSymbol(baseAsset, quoteAsset, tradingMode, deliverDate);
    }
}
