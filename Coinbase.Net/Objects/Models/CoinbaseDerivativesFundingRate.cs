using System;
using System.Text.Json.Serialization;

namespace Coinbase.Net.Objects.Models
{
    /// <summary>
    /// Global Derivatives funding rate
    /// </summary>
    public record CoinbaseDerivativesFundingRate
    {
        /// <summary>
        /// ["<c>index_price</c>"] Index Price
        /// </summary>
        [JsonPropertyName("index_price")]
        public decimal? IndexPrice { get; set; }

        /// <summary>
        /// ["<c>interest_1h</c>"] Interest1h
        /// </summary>
        [JsonPropertyName("interest_1h")]
        public decimal? Interest1h { get; set; }

        /// <summary>
        /// ["<c>interest_8h</c>"] Interest8h
        /// </summary>
        [JsonPropertyName("interest_8h")]
        public decimal? Interest8h { get; set; }

        /// <summary>
        /// ["<c>prev_index_price</c>"] Prev Index Price
        /// </summary>
        [JsonPropertyName("prev_index_price")]
        public decimal? PrevIndexPrice { get; set; }

        /// <summary>
        /// ["<c>timestamp</c>"] Timestamp
        /// </summary>
        [JsonPropertyName("timestamp")]
        public DateTime? Timestamp { get; set; }
    }
}
