using CryptoExchange.Net.Converters.SystemTextJson.MessageHandlers;
using CryptoExchange.Net.Objects;
using CryptoExchange.Net.Objects.Errors;
using System.IO;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Threading.Tasks;

namespace Backpack.Net.Clients.MessageHandlers
{
    internal class BackpackRestMessageHandler : JsonRestMessageHandler
    {
        private readonly ErrorMapping _errorMapping;

        public override JsonSerializerOptions Options { get; } = BackpackExchange._serializerContext;

        public BackpackRestMessageHandler(ErrorMapping errorMapping)
        {
            _errorMapping = errorMapping;
        }

        public override async ValueTask<Error> ParseErrorResponse(
            int httpStatusCode,
            HttpResponseHeaders responseHeaders,
            Stream responseStream)
        {
            var (error, document) = await GetJsonDocument(responseStream).ConfigureAwait(false);
            if (error != null)
                return error;

            using var response = document!;
            var root = response.RootElement;
            if (root.ValueKind != JsonValueKind.Object)
                return new ServerError(ErrorInfo.Unknown);

            var code = root.TryGetProperty("code", out var codeProp) ? codeProp.ToString() : null;
            var message = root.TryGetProperty("message", out var msg) || root.TryGetProperty("msg", out msg)
                ? msg.ToString()
                : null;
            if (code == null)
                return new ServerError(ErrorInfo.Unknown with { Message = message });

            return new ServerError(code, _errorMapping.GetErrorInfo(code, message));
        }
    }
}
