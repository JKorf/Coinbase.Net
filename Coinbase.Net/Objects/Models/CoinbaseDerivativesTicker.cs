using Coinbase.Net.Enums;
using System;
using System.Text.Json.Serialization;

namespace Coinbase.Net.Objects.Models
{
    /// <summary>
    /// Global Derivatives ticker
    /// </summary>
    public record CoinbaseDerivativesTicker
    {
        /// <summary>
        /// ["<c>anchor_max_price</c>"] Anchor Max Price
        /// </summary>
        [JsonPropertyName("anchor_max_price")]
        public decimal? AnchorMaxPrice { get; set; }

        /// <summary>
        /// ["<c>anchor_min_price</c>"] Anchor Min Price
        /// </summary>
        [JsonPropertyName("anchor_min_price")]
        public decimal? AnchorMinPrice { get; set; }

        /// <summary>
        /// ["<c>ask_iv</c>"] Ask Iv
        /// </summary>
        [JsonPropertyName("ask_iv")]
        public decimal? AskIv { get; set; }

        /// <summary>
        /// ["<c>best_ask_amount</c>"] Best Ask Quantity
        /// </summary>
        [JsonPropertyName("best_ask_amount")]
        public decimal? BestAskQuantity { get; set; }

        /// <summary>
        /// ["<c>best_ask_price</c>"] Best Ask Price
        /// </summary>
        [JsonPropertyName("best_ask_price")]
        public decimal? BestAskPrice { get; set; }

        /// <summary>
        /// ["<c>best_bid_amount</c>"] Best Bid Quantity
        /// </summary>
        [JsonPropertyName("best_bid_amount")]
        public decimal? BestBidQuantity { get; set; }

        /// <summary>
        /// ["<c>best_bid_price</c>"] Best Bid Price
        /// </summary>
        [JsonPropertyName("best_bid_price")]
        public decimal? BestBidPrice { get; set; }

        /// <summary>
        /// ["<c>bid_iv</c>"] Bid Iv
        /// </summary>
        [JsonPropertyName("bid_iv")]
        public decimal? BidIv { get; set; }

        /// <summary>
        /// ["<c>current_funding</c>"] Current Funding
        /// </summary>
        [JsonPropertyName("current_funding")]
        public decimal? CurrentFunding { get; set; }

        /// <summary>
        /// ["<c>delivery_price</c>"] Delivery Price
        /// </summary>
        [JsonPropertyName("delivery_price")]
        public decimal? DeliveryPrice { get; set; }

        /// <summary>
        /// ["<c>estimated_delivery_price</c>"] Estimated Delivery Price
        /// </summary>
        [JsonPropertyName("estimated_delivery_price")]
        public decimal? EstimatedDeliveryPrice { get; set; }

        /// <summary>
        /// ["<c>funding_8h</c>"] Funding8h
        /// </summary>
        [JsonPropertyName("funding_8h")]
        public decimal? Funding8h { get; set; }

        /// <summary>
        /// ["<c>greeks</c>"] Greeks
        /// </summary>
        [JsonPropertyName("greeks")]
        public CoinbaseDerivativesGreeks? Greeks { get; set; }

        /// <summary>
        /// ["<c>index_price</c>"] Index Price
        /// </summary>
        [JsonPropertyName("index_price")]
        public decimal? IndexPrice { get; set; }

        /// <summary>
        /// ["<c>instrument_name</c>"] Symbol
        /// </summary>
        [JsonPropertyName("instrument_name")]
        public string Symbol { get; set; } = string.Empty;

        /// <summary>
        /// ["<c>interest_rate</c>"] Interest Rate
        /// </summary>
        [JsonPropertyName("interest_rate")]
        public decimal? InterestRate { get; set; }

        /// <summary>
        /// ["<c>interest_value</c>"] Interest Value
        /// </summary>
        [JsonPropertyName("interest_value")]
        public decimal? InterestValue { get; set; }

        /// <summary>
        /// ["<c>is_anchor_breached</c>"] Is Anchor Breached
        /// </summary>
        [JsonPropertyName("is_anchor_breached")]
        public bool? IsAnchorBreached { get; set; }

        /// <summary>
        /// ["<c>last_price</c>"] Last Price
        /// </summary>
        [JsonPropertyName("last_price")]
        public decimal? LastPrice { get; set; }

        /// <summary>
        /// ["<c>mark_iv</c>"] Mark Iv
        /// </summary>
        [JsonPropertyName("mark_iv")]
        public decimal? MarkIv { get; set; }

        /// <summary>
        /// ["<c>mark_price</c>"] Mark Price
        /// </summary>
        [JsonPropertyName("mark_price")]
        public decimal? MarkPrice { get; set; }

        /// <summary>
        /// ["<c>max_price</c>"] Max Price
        /// </summary>
        [JsonPropertyName("max_price")]
        public decimal? MaxPrice { get; set; }

        /// <summary>
        /// ["<c>min_price</c>"] Min Price
        /// </summary>
        [JsonPropertyName("min_price")]
        public decimal? MinPrice { get; set; }

        /// <summary>
        /// ["<c>open_interest</c>"] Open Interest
        /// </summary>
        [JsonPropertyName("open_interest")]
        public decimal? OpenInterest { get; set; }

        /// <summary>
        /// ["<c>settlement_price</c>"] Settlement Price
        /// </summary>
        [JsonPropertyName("settlement_price")]
        public decimal? SettlementPrice { get; set; }

        /// <summary>
        /// ["<c>state</c>"] State
        /// </summary>
        [JsonPropertyName("state")]
        public CoinbaseDerivativesTickerState? State { get; set; }

        /// <summary>
        /// ["<c>stats</c>"] Stats
        /// </summary>
        [JsonPropertyName("stats")]
        public CoinbaseDerivativesStats? Stats { get; set; }

        /// <summary>
        /// ["<c>timestamp</c>"] Timestamp
        /// </summary>
        [JsonPropertyName("timestamp")]
        public DateTime? Timestamp { get; set; }

        /// <summary>
        /// ["<c>underlying_index</c>"] Underlying Index
        /// </summary>
        [JsonPropertyName("underlying_index")]
        public decimal? UnderlyingIndex { get; set; }

        /// <summary>
        /// ["<c>underlying_price</c>"] Underlying Price
        /// </summary>
        [JsonPropertyName("underlying_price")]
        public decimal? UnderlyingPrice { get; set; }
    }
}
