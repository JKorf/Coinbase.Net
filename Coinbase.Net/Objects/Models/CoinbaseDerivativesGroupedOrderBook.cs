using System;
using System.Text.Json.Serialization;

namespace Coinbase.Net.Objects.Models
{
    /// <summary>
    /// Grouped order book snapshot
    /// </summary>
    public record CoinbaseDerivativesGroupedOrderBook
    {
        /// <summary>
        /// ["<c>instrument_name</c>"] Symbol
        /// </summary>
        [JsonPropertyName("instrument_name")]
        public string Symbol { get; set; } = string.Empty;

        /// <summary>
        /// ["<c>change_id</c>"] Sequence number of this snapshot
        /// </summary>
        [JsonPropertyName("change_id")]
        public long SequenceNumber { get; set; }

        /// <summary>
        /// ["<c>bids</c>"] Bid price levels
        /// </summary>
        [JsonPropertyName("bids")]
        public CoinbaseDerivativesOrderBookEntry[] Bids { get; set; } = [];

        /// <summary>
        /// ["<c>asks</c>"] Ask price levels
        /// </summary>
        [JsonPropertyName("asks")]
        public CoinbaseDerivativesOrderBookEntry[] Asks { get; set; } = [];

        /// <summary>
        /// ["<c>timestamp</c>"] Event timestamp
        /// </summary>
        [JsonPropertyName("timestamp")]
        public DateTime? Timestamp { get; set; }
    }
}
