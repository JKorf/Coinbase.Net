using Coinbase.Net.Enums;
using System.Text.Json.Serialization;

namespace Coinbase.Net.Objects.Models
{
    /// <summary>
    /// Global Derivatives linked order configuration
    /// </summary>
    public record CoinbaseDerivativesLinkedOrderConfiguration
    {
        /// <summary>
        /// Quantity
        /// </summary>
        [JsonPropertyName("amount")]
        public decimal? Quantity { get; set; }

        /// <summary>
        /// Direction
        /// </summary>
        [JsonPropertyName("direction")]
        public CoinbaseDerivativesOrderSide? Direction { get; set; }

        /// <summary>
        /// Label
        /// </summary>
        [JsonPropertyName("label")]
        public string? Label { get; set; }

        /// <summary>
        /// Post Only
        /// </summary>
        [JsonPropertyName("post_only")]
        public bool? PostOnly { get; set; }

        /// <summary>
        /// Price
        /// </summary>
        [JsonPropertyName("price")]
        public decimal? Price { get; set; }

        /// <summary>
        /// Reduce Only
        /// </summary>
        [JsonPropertyName("reduce_only")]
        public bool? ReduceOnly { get; set; }

        /// <summary>
        /// Reject Post Only
        /// </summary>
        [JsonPropertyName("reject_post_only")]
        public bool? RejectPostOnly { get; set; }

        /// <summary>
        /// Time In Force
        /// </summary>
        [JsonPropertyName("time_in_force")]
        public CoinbaseDerivativesTimeInForce? TimeInForce { get; set; }

        /// <summary>
        /// Trigger
        /// </summary>
        [JsonPropertyName("trigger")]
        public CoinbaseDerivativesTriggerPriceType? Trigger { get; set; }

        /// <summary>
        /// Trigger Offset
        /// </summary>
        [JsonPropertyName("trigger_offset")]
        public decimal? TriggerOffset { get; set; }

        /// <summary>
        /// Trigger Price
        /// </summary>
        [JsonPropertyName("trigger_price")]
        public decimal? TriggerPrice { get; set; }

        /// <summary>
        /// Type
        /// </summary>
        [JsonPropertyName("type")]
        public CoinbaseDerivativesOrderType? Type { get; set; }
    }
}
