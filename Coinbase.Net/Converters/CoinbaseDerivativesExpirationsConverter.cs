using Coinbase.Net.Objects.Models;
using System;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;

namespace Coinbase.Net.Converters
{
    internal sealed class CoinbaseDerivativesExpirationsConverter : JsonConverter<CoinbaseDerivativesExpirations>
    {
        public CoinbaseDerivativesExpirationsConverter() { }

        public override CoinbaseDerivativesExpirations Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            using var document = JsonDocument.ParseValue(ref reader);
            if (document.RootElement.ValueKind != JsonValueKind.Object)
                throw new JsonException("Expected an object containing expiration labels");

            var typeInfo = (JsonTypeInfo<CoinbaseDerivativesExpirationDates>)options.GetTypeInfo(typeof(CoinbaseDerivativesExpirationDates));
            var expirations = new CoinbaseDerivativesExpirations();
            foreach (var property in document.RootElement.EnumerateObject())
            {
                if (property.Name is "future" or "option")
                {
                    expirations.Combined = document.RootElement.Deserialize(typeInfo);
                    break;
                }

                expirations.ByAssetOrPair.Add(property.Name, property.Value.Deserialize(typeInfo)
                    ?? throw new JsonException("Expected expiration labels for " + property.Name));
            }

            return expirations;
        }

        public override void Write(Utf8JsonWriter writer, CoinbaseDerivativesExpirations value, JsonSerializerOptions options)
        {
            var typeInfo = (JsonTypeInfo<CoinbaseDerivativesExpirationDates>)options.GetTypeInfo(typeof(CoinbaseDerivativesExpirationDates));
            if (value.Combined != null)
            {
                JsonSerializer.Serialize(writer, value.Combined, typeInfo);
                return;
            }

            writer.WriteStartObject();
            foreach (var entry in value.ByAssetOrPair)
            {
                writer.WritePropertyName(entry.Key);
                JsonSerializer.Serialize(writer, entry.Value, typeInfo);
            }
            writer.WriteEndObject();
        }
    }
}
