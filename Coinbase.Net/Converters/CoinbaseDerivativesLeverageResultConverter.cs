using Coinbase.Net.Objects.Internal;
using Coinbase.Net.Objects.Models;
using System;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;

namespace Coinbase.Net.Converters
{
    internal sealed class CoinbaseDerivativesLeverageResultConverter : JsonConverter<CoinbaseDerivativesLeverageResult>
    {
        public override CoinbaseDerivativesLeverageResult Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            if (reader.TokenType == JsonTokenType.StartArray)
            {
                var arrayType = (JsonTypeInfo<CoinbaseDerivativesLeverageDetails[]>)options.GetTypeInfo(typeof(CoinbaseDerivativesLeverageDetails[]));
                return new CoinbaseDerivativesLeverageResult(JsonSerializer.Deserialize(ref reader, arrayType)!);
            }

            if (reader.TokenType != JsonTokenType.StartObject)
                throw new JsonException("Expected a leverage object or array.");

            using var document = JsonDocument.ParseValue(ref reader);
            var result = document.RootElement;
            if (!result.EnumerateObject().MoveNext())
                return new CoinbaseDerivativesLeverageResult([]);

            var itemType = (JsonTypeInfo<CoinbaseDerivativesLeverageDetails>)options.GetTypeInfo(typeof(CoinbaseDerivativesLeverageDetails));
            return new CoinbaseDerivativesLeverageResult([result.Deserialize(itemType)!]);
        }

        public override void Write(Utf8JsonWriter writer, CoinbaseDerivativesLeverageResult value, JsonSerializerOptions options)
        {
            var arrayType = (JsonTypeInfo<CoinbaseDerivativesLeverageDetails[]>)options.GetTypeInfo(typeof(CoinbaseDerivativesLeverageDetails[]));
            JsonSerializer.Serialize(writer, value.Items, arrayType);
        }
    }
}
