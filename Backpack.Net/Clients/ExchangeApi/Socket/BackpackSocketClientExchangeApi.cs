using System;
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
using Backpack.Net.Interfaces.Clients.ExchangeApi;
using Backpack.Net.Objects.Models;
using Backpack.Net.Objects.Options;
using Backpack.Net.Objects.Sockets.Subscriptions;

namespace Backpack.Net.Clients.ExchangeApi
{
    /// <summary>
    /// Client providing access to the Backpack Exchange websocket Api
    /// </summary>
    internal partial class BackpackSocketClientExchangeApi : SocketApiClient<BackpackEnvironment, BackpackAuthenticationProvider, BackpackCredentials>, IBackpackSocketClientExchangeApi
    {
        #region fields
        private readonly BackpackSocketClientExchangeSharedApi _sharedApi;

        protected override ErrorMapping ErrorMapping => BackpackErrors.Errors;
        #endregion

        #region constructor/destructor

        /// <summary>
        /// ctor
        /// </summary>
        internal BackpackSocketClientExchangeApi(ILoggerFactory? loggerFactory, BackpackSocketOptions options) :
            base(loggerFactory, BackpackExchange.Metadata.Id, options.Environment.SocketClientAddress!, options, options.ExchangeOptions)
        {
        }
        #endregion

        /// <inheritdoc />
        protected override IMessageSerializer CreateSerializer() => new SystemTextJsonMessageSerializer(BackpackExchange._serializerContext);
        /// <inheritdoc />
        public override ISocketMessageHandler CreateMessageConverter(WebSocketMessageType messageType) => new BackpackSocketSpotMessageHandler();

        /// <inheritdoc />
        protected override BackpackAuthenticationProvider CreateAuthenticationProvider(BackpackCredentials credentials)
            => new BackpackAuthenticationProvider(credentials);

        /// <inheritdoc />
        public IBackpackSocketClientExchangeSharedApi SharedApi => _sharedApi;

        /// <inheritdoc />
        public async Task<WebSocketResult<UpdateSubscription>> SubscribeToXXXUpdatesAsync(Action<DataEvent<BackpackModel>> onMessage, CancellationToken ct = default)
        {
            var internalHandler = new Action<DateTime, string?, BackpackModel>((receiveTime, originalData, data) =>
            {
                //UpdateTimeOffset(data.Timestamp);

                onMessage(
                    new DataEvent<BackpackModel>(BackpackExchange.Metadata.Id, data, receiveTime, originalData)
                        .WithUpdateType(SocketUpdateType.Update)
                        //.WithStreamId(data.Stream)
                        //.WithSymbol(data.Symbol)
                        //.WithDataTimestamp(data.EventTime, GetTimeOffset())
                    );
            });

            var subscription = new BackpackSubscription<BackpackModel>(_logger, new [] { "XXX" }, internalHandler, false);
            return await SubscribeAsync(subscription, ct).ConfigureAwait(false);
        }

        /// <inheritdoc />
        public override string FormatSymbol(string baseAsset, string quoteAsset, TradingMode tradingMode, DateTime? deliverDate = null)
            => BackpackExchange.FormatSymbol(baseAsset, quoteAsset, tradingMode, deliverDate);
    }
}
