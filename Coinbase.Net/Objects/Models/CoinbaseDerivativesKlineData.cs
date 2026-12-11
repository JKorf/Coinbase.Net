using Coinbase.Net.Enums;
using System;
using System.Text.Json.Serialization;

namespace Coinbase.Net.Objects.Models
{
    /// <summary>
    /// Global Derivatives kline data
    /// </summary>
    public record CoinbaseDerivativesKlineData
    {
        /// <summary>
        /// ["<c>close</c>"] Close
        /// </summary>
        [JsonPropertyName("close")]
        public decimal[]? Close { get; set; }

        /// <summary>
        /// ["<c>cost</c>"] Cost
        /// </summary>
        [JsonPropertyName("cost")]
        public decimal[]? Cost { get; set; }

        /// <summary>
        /// ["<c>high</c>"] High
        /// </summary>
        [JsonPropertyName("high")]
        public decimal[]? High { get; set; }

        /// <summary>
        /// ["<c>low</c>"] Low
        /// </summary>
        [JsonPropertyName("low")]
        public decimal[]? Low { get; set; }

        /// <summary>
        /// ["<c>open</c>"] Open
        /// </summary>
        [JsonPropertyName("open")]
        public decimal[]? Open { get; set; }

        /// <summary>
        /// ["<c>status</c>"] Status
        /// </summary>
        [JsonPropertyName("status")]
        public CoinbaseDerivativesKlineDataStatus? Status { get; set; }

        /// <summary>
        /// ["<c>ticks</c>"] Ticks
        /// </summary>
        [JsonPropertyName("ticks")]
        public DateTime[]? Ticks { get; set; }

        /// <summary>
        /// ["<c>volume</c>"] Quantity
        /// </summary>
        [JsonPropertyName("volume")]
        public decimal[]? Quantity { get; set; }
    }
}
