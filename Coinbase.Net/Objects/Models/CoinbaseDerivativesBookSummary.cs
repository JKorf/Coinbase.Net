using System;
using System.Text.Json.Serialization;

namespace Coinbase.Net.Objects.Models
{
    /// <summary>
    /// Global Derivatives book summary
    /// </summary>
    public record CoinbaseDerivativesBookSummary
    {
        /// <summary>
        /// ["<c>ask_price</c>"] Ask Price
        /// </summary>
        [JsonPropertyName("ask_price")]
        public decimal? AskPrice { get; set; }

        /// <summary>
        /// ["<c>base_currency</c>"] Base Asset
        /// </summary>
        [JsonPropertyName("base_currency")]
        public string BaseAsset { get; set; } = string.Empty;

        /// <summary>
        /// ["<c>bid_price</c>"] Bid Price
        /// </summary>
        [JsonPropertyName("bid_price")]
        public decimal? BidPrice { get; set; }

        /// <summary>
        /// ["<c>creation_timestamp</c>"] Create Time
        /// </summary>
        [JsonPropertyName("creation_timestamp")]
        public DateTime? CreateTime { get; set; }

        /// <summary>
        /// ["<c>current_funding</c>"] Current Funding
        /// </summary>
        [JsonPropertyName("current_funding")]
        public decimal? CurrentFunding { get; set; }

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
        /// ["<c>high</c>"] High
        /// </summary>
        [JsonPropertyName("high")]
        public decimal? High { get; set; }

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
        /// ["<c>last</c>"] Last
        /// </summary>
        [JsonPropertyName("last")]
        public decimal? Last { get; set; }

        /// <summary>
        /// ["<c>low</c>"] Low
        /// </summary>
        [JsonPropertyName("low")]
        public decimal? Low { get; set; }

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
        /// ["<c>mid_price</c>"] Mid Price
        /// </summary>
        [JsonPropertyName("mid_price")]
        public decimal? MidPrice { get; set; }

        /// <summary>
        /// ["<c>open_interest</c>"] Open Interest
        /// </summary>
        [JsonPropertyName("open_interest")]
        public decimal? OpenInterest { get; set; }

        /// <summary>
        /// ["<c>price_change</c>"] Price Change
        /// </summary>
        [JsonPropertyName("price_change")]
        public decimal? PriceChange { get; set; }

        /// <summary>
        /// ["<c>quote_currency</c>"] Quote Asset
        /// </summary>
        [JsonPropertyName("quote_currency")]
        public string QuoteAsset { get; set; } = string.Empty;

        /// <summary>
        /// ["<c>underlying_index</c>"] Underlying Index
        /// </summary>
        [JsonPropertyName("underlying_index")]
        public string? UnderlyingIndex { get; set; }

        /// <summary>
        /// ["<c>underlying_price</c>"] Underlying Price
        /// </summary>
        [JsonPropertyName("underlying_price")]
        public decimal? UnderlyingPrice { get; set; }

        /// <summary>
        /// ["<c>volume</c>"] Quantity
        /// </summary>
        [JsonPropertyName("volume")]
        public decimal? Quantity { get; set; }

        /// <summary>
        /// ["<c>volume_notional</c>"] Notional Quantity
        /// </summary>
        [JsonPropertyName("volume_notional")]
        public decimal? NotionalQuantity { get; set; }

        /// <summary>
        /// ["<c>volume_usd</c>"] Quantity Usd
        /// </summary>
        [JsonPropertyName("volume_usd")]
        public decimal? QuantityUsd { get; set; }
    }
}
