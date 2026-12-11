using System;
using System.Text.Json.Serialization;

namespace Coinbase.Net.Objects.Models
{
    /// <summary>
    /// Best bid and ask quote
    /// </summary>
    public record CoinbaseDerivativesQuote
    {
        /// <summary>
        /// ["<c>timestamp</c>"] Event timestamp
        /// </summary>
        [JsonPropertyName("timestamp")]
        public DateTime Timestamp { get; set; }

        /// <summary>
        /// ["<c>instrument_name</c>"] Symbol
        /// </summary>
        [JsonPropertyName("instrument_name")]
        public string Symbol { get; set; } = string.Empty;

        /// <summary>
        /// ["<c>best_bid_price</c>"] Best bid price
        /// </summary>
        [JsonPropertyName("best_bid_price")]
        public decimal? BestBidPrice { get; set; }

        /// <summary>
        /// ["<c>best_bid_amount</c>"] Best bid quantity
        /// </summary>
        [JsonPropertyName("best_bid_amount")]
        public decimal? BestBidQuantity { get; set; }

        /// <summary>
        /// ["<c>best_ask_price</c>"] Best ask price
        /// </summary>
        [JsonPropertyName("best_ask_price")]
        public decimal? BestAskPrice { get; set; }

        /// <summary>
        /// ["<c>best_ask_amount</c>"] Best ask quantity
        /// </summary>
        [JsonPropertyName("best_ask_amount")]
        public decimal? BestAskQuantity { get; set; }
    }
}
