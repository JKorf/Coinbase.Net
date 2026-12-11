using CryptoExchange.Net.Converters.MessageParsing.DynamicConverters;
using CryptoExchange.Net.Converters.SystemTextJson;
using CryptoExchange.Net.Converters.SystemTextJson.MessageHandlers;
using System.Text.Json;

namespace Coinbase.Net.Clients.MessageHandlers
{
    internal sealed class CoinbaseDerivativesSocketMessageHandler : JsonSocketMessageHandler
    {
        public override JsonSerializerOptions Options { get; } = SerializerOptions.WithConverters(CoinbaseExchange._serializerContext);

        protected override MessageTypeDefinition[] TypeEvaluators { get; } =
        [
            new MessageTypeDefinition
            {
                ForceIfFound = true,
                Fields = [new PropertyFieldReference("id")],
                TypeIdentifierCallback = fields => fields.FieldValue("id")!
            },
            new MessageTypeDefinition
            {
                Fields =
                [
                    new PropertyFieldReference("method").WithEqualConstraint("subscription"),
                    new PropertyFieldReference("channel") { Depth = 2 }
                ],
                TypeIdentifierCallback = fields => fields.FieldValue("channel")!
            }
        ];
    }
}
