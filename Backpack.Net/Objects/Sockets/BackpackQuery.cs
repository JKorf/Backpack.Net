using CryptoExchange.Net;
using CryptoExchange.Net.Objects;
using CryptoExchange.Net.Sockets;
using CryptoExchange.Net.Sockets.Default;
using CryptoExchange.Net.Sockets.Default.Routing;
using System;
using System.Globalization;

namespace Backpack.Net.Objects.Sockets
{
    internal class BackpackQuery : Query<BackpackSocketResponse>
    {
        public BackpackQuery(string method, string[] topics, string[]? signature = null)
            : this(new BackpackSocketRequest(ExchangeHelpers.NextId().ToString(CultureInfo.InvariantCulture), method, topics, signature))
        {
        }

        private BackpackQuery(BackpackSocketRequest request) : base(request, request.Signature != null)
        {
            MessageRouter = MessageRouter.CreateForQuery<BackpackSocketResponse>(request.Id, HandleMessage);
        }

        private static CallResult<BackpackSocketResponse> HandleMessage(SocketConnection connection, DateTime receiveTime, string? originalData, BackpackSocketResponse message)
        {
            if (message.Error == null)
                return CallResult.Ok(message, originalData);

            var code = message.Error.Code.ToString(CultureInfo.InvariantCulture);
            return CallResult.Fail<BackpackSocketResponse>(
                new ServerError(code, BackpackErrors.Errors.GetErrorInfo(code, message.Error.Message)), originalData);
        }
    }
}
