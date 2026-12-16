using CryptoExchange.Net.Objects;
using CryptoExchange.Net.Sockets;
using CryptoExchange.Net.Sockets.Default;
using CryptoExchange.Net.Sockets.Default.Routing;
using System;
using Backpack.Net.Objects.Models;

namespace Backpack.Net.Objects.Sockets
{
    internal class BackpackQuery<T> : Query<T>
    {
        public BackpackQuery(BackpackModel request, bool authenticated, int weight = 1) : base(request, authenticated, weight)
        {
            MessageRouter = MessageRouter.CreateForQuery<T>("", HandleMessage);
        }

        public CallResult<T> HandleMessage(SocketConnection connection, DateTime receiveTime, string? originalData, T message)
        {
            return CallResult.Ok(message, originalData);
        }
    }
}
