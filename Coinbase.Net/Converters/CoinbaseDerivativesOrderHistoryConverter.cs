using Coinbase.Net.Objects.Models;
using System;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;

namespace Coinbase.Net.Converters
{
    internal sealed class CoinbaseDerivativesOrderHistoryConverter : JsonConverter<CoinbaseDerivativesOrderHistory>
    {
        public override CoinbaseDerivativesOrderHistory Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            var orderType = (JsonTypeInfo<CoinbaseDerivativesOrder[]>)options.GetTypeInfo(typeof(CoinbaseDerivativesOrder[]));
            if (reader.TokenType == JsonTokenType.StartArray)
                return new CoinbaseDerivativesOrderHistory { Orders = JsonSerializer.Deserialize(ref reader, orderType)! };

            using var document = JsonDocument.ParseValue(ref reader);
            var result = document.RootElement;
            if (result.ValueKind != JsonValueKind.Object || !result.TryGetProperty("orders", out var orders))
                throw new JsonException("Expected a CoinbaseDerivatives order array or an object containing orders.");

            return new CoinbaseDerivativesOrderHistory
            {
                Orders = orders.Deserialize(orderType) ?? [],
                Continuation = result.TryGetProperty("continuation", out var continuation) ? continuation.GetString() : null
            };
        }

        public override void Write(Utf8JsonWriter writer, CoinbaseDerivativesOrderHistory value, JsonSerializerOptions options)
        {
            var orderType = (JsonTypeInfo<CoinbaseDerivativesOrder[]>)options.GetTypeInfo(typeof(CoinbaseDerivativesOrder[]));
            writer.WriteStartObject();
            writer.WritePropertyName("orders");
            JsonSerializer.Serialize(writer, value.Orders, orderType);
            writer.WriteString("continuation", value.Continuation);
            writer.WriteEndObject();
        }
    }
}
