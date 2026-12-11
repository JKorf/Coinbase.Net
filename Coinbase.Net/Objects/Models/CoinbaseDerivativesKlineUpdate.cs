using System;
using System.Text.Json.Serialization;

namespace Coinbase.Net.Objects.Models
{
    /// <summary>
    /// TradingView candlestick update
    /// </summary>
    public record CoinbaseDerivativesKlineUpdate
    {
        /// <summary>
        /// ["<c>tick</c>"] Event timestamp
        /// </summary>
        [JsonPropertyName("tick")]
        public DateTime Timestamp { get; set; }

        /// <summary>
        /// ["<c>volume</c>"] Quantity
        /// </summary>
        [JsonPropertyName("volume")]
        public decimal Quantity { get; set; }

        /// <summary>
        /// ["<c>cost</c>"] Quote quantity
        /// </summary>
        [JsonPropertyName("cost")]
        public decimal QuoteQuantity { get; set; }

        /// <summary>
        /// ["<c>open</c>"] Open
        /// </summary>
        [JsonPropertyName("open")]
        public decimal Open { get; set; }

        /// <summary>
        /// ["<c>close</c>"] Close
        /// </summary>
        [JsonPropertyName("close")]
        public decimal Close { get; set; }

        /// <summary>
        /// ["<c>high</c>"] High
        /// </summary>
        [JsonPropertyName("high")]
        public decimal High { get; set; }

        /// <summary>
        /// ["<c>low</c>"] Low
        /// </summary>
        [JsonPropertyName("low")]
        public decimal Low { get; set; }
    }
}
