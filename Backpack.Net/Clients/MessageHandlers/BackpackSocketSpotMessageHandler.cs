using CryptoExchange.Net.Converters.MessageParsing.DynamicConverters;
using System.Text.Json;
using CryptoExchange.Net.Converters.SystemTextJson.MessageHandlers;

namespace Backpack.Net.Clients.MessageHandlers
{
    internal class BackpackSocketSpotMessageHandler : JsonSocketMessageHandler
    {
        public override JsonSerializerOptions Options { get; } = BackpackExchange._serializerContext;

        public BackpackSocketSpotMessageHandler()
        {
        }

        protected override MessageTypeDefinition[] TypeEvaluators { get; } = [

#warning TODO

            //new MessageTypeDefinition {
            //    Fields = [
            //        new PropertyFieldReference("stream"),
            //    ],
            //    TypeIdentifierCallback = x => x.FieldValue("stream")!,
            //},

            //new MessageTypeDefinition {
            //    ForceIfFound = true,
            //    Fields = [
            //        new PropertyFieldReference("id"),
            //    ],
            //    TypeIdentifierCallback = x => x.FieldValue("id")!,
            //}
        ];
    }
}
