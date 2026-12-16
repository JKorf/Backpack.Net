using CryptoExchange.Net.Objects;
using CryptoExchange.Net.Sockets;
using CryptoExchange.Net.Sockets.Default;
using CryptoExchange.Net.Sockets.Default.Routing;
using Microsoft.Extensions.Logging;
using System;

namespace Backpack.Net.Objects.Sockets.Subscriptions
{
    /// <inheritdoc />
    internal class BackpackSubscription<T> : Subscription
    {
        private readonly Action<DateTime, string?, T> _handler;
        private readonly string[] _topics;

        public BackpackSubscription(ILogger logger, string[] topics, bool authenticated, Action<DateTime, string?, T> handler) : base(logger, authenticated)
        {
            _handler = handler;
            _topics = topics;
            IndividualSubscriptionCount = topics.Length;

            MessageRouter = MessageRouter.CreateForEvent<T>(topics, DoHandleMessage);
        }

        /// <inheritdoc />
        protected override Query GetSubQuery(SocketConnection connection)
            => new BackpackQuery("SUBSCRIBE", _topics, Authenticated
                ? ((BackpackAuthenticationProvider)connection.ApiClient.GetAuthenticationProvider()!).GetSubscriptionSignature(connection.ApiClient)
                : null);

        /// <inheritdoc />
        protected override Query GetUnsubQuery(SocketConnection connection)
            => new BackpackQuery("UNSUBSCRIBE", _topics, Authenticated
                ? [((BackpackAuthenticationProvider)connection.ApiClient.GetAuthenticationProvider()!).ApiCredentials.Key]
                : null);

        /// <inheritdoc />
        public CallResult DoHandleMessage(SocketConnection connection, DateTime receiveTime, string? originalData, T message)
        {
            _handler.Invoke(receiveTime, originalData, message);
            return CallResult.Ok();
        }
    }
}
