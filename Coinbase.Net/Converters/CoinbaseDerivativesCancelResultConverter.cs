using Coinbase.Net.Objects.Models;
using System;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;

namespace Coinbase.Net.Converters
{
    internal sealed class CoinbaseDerivativesCancelResultConverter : JsonConverter<CoinbaseDerivativesCancelResult>
    {
        public override CoinbaseDerivativesCancelResult Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            if (reader.TokenType == JsonTokenType.Number)
                return new CoinbaseDerivativesCancelResult { CanceledCount = reader.GetInt32() };

            var reportType = (JsonTypeInfo<CoinbaseDerivativesCancellationReport[]>)options.GetTypeInfo(typeof(CoinbaseDerivativesCancellationReport[]));
            return new CoinbaseDerivativesCancelResult { Reports = JsonSerializer.Deserialize(ref reader, reportType) };
        }

        public override void Write(Utf8JsonWriter writer, CoinbaseDerivativesCancelResult value, JsonSerializerOptions options)
        {
            if (value.CanceledCount.HasValue)
            {
                writer.WriteNumberValue(value.CanceledCount.Value);
                return;
            }

            var reportType = (JsonTypeInfo<CoinbaseDerivativesCancellationReport[]>)options.GetTypeInfo(typeof(CoinbaseDerivativesCancellationReport[]));
            JsonSerializer.Serialize(writer, value.Reports ?? [], reportType);
        }
    }
}
