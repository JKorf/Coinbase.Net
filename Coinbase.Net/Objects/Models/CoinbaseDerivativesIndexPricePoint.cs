using CryptoExchange.Net.Converters;
using CryptoExchange.Net.Converters.SystemTextJson;
using System;
using System.Text.Json.Serialization;

namespace Coinbase.Net.Objects.Models
{
    /// <summary>
    /// A historical index price
    /// </summary>
    [JsonConverter(typeof(ArrayConverter<CoinbaseDerivativesIndexPricePoint>))]
    public record CoinbaseDerivativesIndexPricePoint
    {
        /// <summary>
        /// Timestamp in UTC
        /// </summary>
        [ArrayProperty(0)]
        [JsonConverter(typeof(DateTimeConverter))]
        public DateTime Timestamp { get; set; }

        /// <summary>
        /// Index price
        /// </summary>
        [ArrayProperty(1)]
        public decimal Price { get; set; }
    }
}
