using CryptoExchange.Net.Converters.MessageParsing.DynamicConverters;
using System.Text.Json;
using CryptoExchange.Net.Converters.SystemTextJson.MessageHandlers;

namespace Backpack.Net.Clients.MessageHandlers
{
    internal class BackpackSocketMessageHandler : JsonSocketMessageHandler
    {
        public override JsonSerializerOptions Options { get; } = BackpackExchange._serializerContext;

        protected override MessageTypeDefinition[] TypeEvaluators { get; } =
        [
            new MessageTypeDefinition
            {
                Fields = [new PropertyFieldReference("stream")],
                TypeIdentifierCallback = x => x.FieldValue("stream")!
            },
            new MessageTypeDefinition
            {
                Fields = [new PropertyFieldReference("id")],
                TypeIdentifierCallback = x => x.FieldValue("id")!
            }
        ];
    }
}
