using Coinbase.Net.Enums;
using System;
using System.Text.Json.Serialization;

namespace Coinbase.Net.Objects.Models
{
    /// <summary>
    /// Global Derivatives trigger order history record
    /// </summary>
    public record CoinbaseDerivativesTriggerOrderHistoryRecord
    {
        /// <summary>
        /// ["<c>amount</c>"] Quantity
        /// </summary>
        [JsonPropertyName("amount")]
        public decimal? Quantity { get; set; }

        /// <summary>
        /// ["<c>direction</c>"] Direction
        /// </summary>
        [JsonPropertyName("direction")]
        public CoinbaseDerivativesOrderSide? Direction { get; set; }

        /// <summary>
        /// ["<c>instrument_name</c>"] Symbol
        /// </summary>
        [JsonPropertyName("instrument_name")]
        public string Symbol { get; set; } = string.Empty;

        /// <summary>
        /// ["<c>is_secondary_oto</c>"] Is Secondary Oto
        /// </summary>
        [JsonPropertyName("is_secondary_oto")]
        public bool? IsSecondaryOto { get; set; }

        /// <summary>
        /// ["<c>label</c>"] Label
        /// </summary>
        [JsonPropertyName("label")]
        public string? Label { get; set; }

        /// <summary>
        /// ["<c>last_update_timestamp</c>"] Update Time
        /// </summary>
        [JsonPropertyName("last_update_timestamp")]
        public DateTime? UpdateTime { get; set; }

        /// <summary>
        /// ["<c>oco_ref</c>"] Oco Ref
        /// </summary>
        [JsonPropertyName("oco_ref")]
        public string? OcoRef { get; set; }

        /// <summary>
        /// ["<c>order_id</c>"] Order Id
        /// </summary>
        [JsonPropertyName("order_id")]
        public string OrderId { get; set; } = string.Empty;

        /// <summary>
        /// ["<c>order_state</c>"] Status
        /// </summary>
        [JsonPropertyName("order_state")]
        public string Status { get; set; } = string.Empty;

        /// <summary>
        /// ["<c>order_type</c>"] Order Type
        /// </summary>
        [JsonPropertyName("order_type")]
        public CoinbaseDerivativesTriggerOrderHistoryRecordOrderType? OrderType { get; set; }

        /// <summary>
        /// ["<c>post_only</c>"] Post Only
        /// </summary>
        [JsonPropertyName("post_only")]
        public bool? PostOnly { get; set; }

        /// <summary>
        /// ["<c>price</c>"] Price
        /// </summary>
        [JsonPropertyName("price")]
        public decimal? Price { get; set; }

        /// <summary>
        /// ["<c>reduce_only</c>"] Reduce Only
        /// </summary>
        [JsonPropertyName("reduce_only")]
        public bool? ReduceOnly { get; set; }

        /// <summary>
        /// ["<c>request</c>"] Request
        /// </summary>
        [JsonPropertyName("request")]
        public string Request { get; set; } = string.Empty;

        /// <summary>
        /// ["<c>source</c>"] Source
        /// </summary>
        [JsonPropertyName("source")]
        public string? Source { get; set; }

        /// <summary>
        /// ["<c>timestamp</c>"] Timestamp
        /// </summary>
        [JsonPropertyName("timestamp")]
        public DateTime? Timestamp { get; set; }

        /// <summary>
        /// ["<c>trigger</c>"] Trigger
        /// </summary>
        [JsonPropertyName("trigger")]
        public CoinbaseDerivativesTriggerPriceType? Trigger { get; set; }

        /// <summary>
        /// ["<c>trigger_offset</c>"] Trigger Offset
        /// </summary>
        [JsonPropertyName("trigger_offset")]
        public decimal? TriggerOffset { get; set; }

        /// <summary>
        /// ["<c>trigger_order_id</c>"] Trigger Order Id
        /// </summary>
        [JsonPropertyName("trigger_order_id")]
        public string TriggerOrderId { get; set; } = string.Empty;

        /// <summary>
        /// ["<c>trigger_price</c>"] Trigger Price
        /// </summary>
        [JsonPropertyName("trigger_price")]
        public decimal? TriggerPrice { get; set; }
    }
}
