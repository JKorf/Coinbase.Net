using Coinbase.Net.Enums;
using System;
using System.Text.Json.Serialization;

namespace Coinbase.Net.Objects.Models
{
    /// <summary>
    /// Order book snapshot or change
    /// </summary>
    public record CoinbaseDerivativesOrderBookUpdate
    {
        /// <summary>
        /// ["<c>instrument_name</c>"] Symbol
        /// </summary>
        [JsonPropertyName("instrument_name")]
        public string Symbol { get; set; } = string.Empty;

        /// <summary>
        /// ["<c>change_id</c>"] Sequence number of this update
        /// </summary>
        [JsonPropertyName("change_id")]
        public long SequenceNumber { get; set; }

        /// <summary>
        /// ["<c>prev_change_id</c>"] Sequence number of the previous update
        /// </summary>
        [JsonPropertyName("prev_change_id")]
        public long? PreviousSequenceNumber { get; set; }

        /// <summary>
        /// ["<c>asks</c>"] Ask price level changes
        /// </summary>
        [JsonPropertyName("asks")]
        public CoinbaseDerivativesOrderBookChange[] Asks { get; set; } = [];

        /// <summary>
        /// ["<c>bids</c>"] Bid price level changes
        /// </summary>
        [JsonPropertyName("bids")]
        public CoinbaseDerivativesOrderBookChange[] Bids { get; set; } = [];

        /// <summary>
        /// ["<c>timestamp</c>"] Event timestamp
        /// </summary>
        [JsonPropertyName("timestamp")]
        public DateTime? Timestamp { get; set; }

        /// <summary>
        /// ["<c>type</c>"] Whether this is a snapshot or a change
        /// </summary>
        [JsonPropertyName("type")]
        public CoinbaseDerivativesNotificationType Type { get; set; }
    }
}
