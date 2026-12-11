using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Coinbase.Net.Converters
{
    // Perpetual instruments use a far-future millisecond timestamp.
    internal sealed class CoinbaseDerivativesExpirationTimeConverter : JsonConverter<DateTime>
    {
        public CoinbaseDerivativesExpirationTimeConverter() { }

        public override DateTime Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
            => DateTimeOffset.FromUnixTimeMilliseconds(reader.GetInt64()).UtcDateTime;

        public override void Write(Utf8JsonWriter writer, DateTime value, JsonSerializerOptions options)
            => writer.WriteNumberValue(new DateTimeOffset(value).ToUnixTimeMilliseconds());
    }
}
