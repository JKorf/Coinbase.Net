using CryptoExchange.Net.Converters;
using CryptoExchange.Net.Converters.SystemTextJson;
using System;
using System.Text.Json.Serialization;

namespace Coinbase.Net.Objects.Models
{
    /// <summary>
    /// Page of historical volatility index candles
    /// </summary>
    public record CoinbaseDerivativesVolatilityIndexData
    {
        /// <summary>
        /// ["<c>data</c>"] Volatility index candles
        /// </summary>
        [JsonPropertyName("data")]
        public CoinbaseDerivativesVolatilityIndexKline[] Data { get; set; } = [];

        /// <summary>
        /// ["<c>continuation</c>"] End time to use for the next request
        /// </summary>
        [JsonPropertyName("continuation")]
        public DateTime? ContinuationTime { get; set; }
    }

    /// <summary>
    /// A volatility index candle
    /// </summary>
    [JsonConverter(typeof(ArrayConverter<CoinbaseDerivativesVolatilityIndexKline>))]
    public record CoinbaseDerivativesVolatilityIndexKline
    {
        /// <summary>
        /// Candle open time
        /// </summary>
        [ArrayProperty(0)]
        [JsonConverter(typeof(DateTimeConverter))]
        public DateTime OpenTime { get; set; }

        /// <summary>
        /// Opening value
        /// </summary>
        [ArrayProperty(1)]
        public decimal Open { get; set; }

        /// <summary>
        /// Highest value
        /// </summary>
        [ArrayProperty(2)]
        public decimal High { get; set; }

        /// <summary>
        /// Lowest value
        /// </summary>
        [ArrayProperty(3)]
        public decimal Low { get; set; }

        /// <summary>
        /// Closing value
        /// </summary>
        [ArrayProperty(4)]
        public decimal Close { get; set; }
    }
}
