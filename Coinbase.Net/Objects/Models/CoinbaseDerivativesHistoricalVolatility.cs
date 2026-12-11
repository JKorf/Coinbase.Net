using CryptoExchange.Net.Converters;
using CryptoExchange.Net.Converters.SystemTextJson;
using System;
using System.Text.Json.Serialization;

namespace Coinbase.Net.Objects.Models
{
    /// <summary>
    /// A historical volatility point
    /// </summary>
    [JsonConverter(typeof(ArrayConverter<CoinbaseDerivativesHistoricalVolatility>))]
    public record CoinbaseDerivativesHistoricalVolatility
    {
        /// <summary>
        /// Timestamp in UTC
        /// </summary>
        [ArrayProperty(0)]
        [JsonConverter(typeof(DateTimeConverter))]
        public DateTime Timestamp { get; set; }

        /// <summary>
        /// Historical volatility
        /// </summary>
        [ArrayProperty(1)]
        public decimal Value { get; set; }
    }
}
