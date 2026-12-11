using Coinbase.Net.Enums;
using System;
using System.Text.Json.Serialization;

namespace Coinbase.Net.Objects.Models
{
    /// <summary>
    /// Global Derivatives public trade
    /// </summary>
    public record CoinbaseDerivativesPublicTrade
    {
        /// <summary>
        /// ["<c>amount</c>"] Quantity
        /// </summary>
        [JsonPropertyName("amount")]
        public decimal? Quantity { get; set; }

        /// <summary>
        /// ["<c>block_rfq_id</c>"] Block Rfq Id
        /// </summary>
        [JsonPropertyName("block_rfq_id")]
        public long? BlockRfqId { get; set; }

        /// <summary>
        /// ["<c>block_trade_id</c>"] Block Trade Id
        /// </summary>
        [JsonPropertyName("block_trade_id")]
        public string? BlockTradeId { get; set; }

        /// <summary>
        /// ["<c>block_trade_leg_count</c>"] Block Trade Leg Count
        /// </summary>
        [JsonPropertyName("block_trade_leg_count")]
        public long? BlockTradeLegCount { get; set; }

        /// <summary>
        /// ["<c>combo_id</c>"] Combo Id
        /// </summary>
        [JsonPropertyName("combo_id")]
        public string? ComboId { get; set; }

        /// <summary>
        /// ["<c>combo_trade_id</c>"] Combo Trade Id
        /// </summary>
        [JsonPropertyName("combo_trade_id")]
        public string? ComboTradeId { get; set; }

        /// <summary>
        /// ["<c>contracts</c>"] Contract Quantity
        /// </summary>
        [JsonPropertyName("contracts")]
        public decimal? ContractQuantity { get; set; }

        /// <summary>
        /// ["<c>direction</c>"] Direction
        /// </summary>
        [JsonPropertyName("direction")]
        public CoinbaseDerivativesOrderSide? Direction { get; set; }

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
        /// ["<c>iv</c>"] Iv
        /// </summary>
        [JsonPropertyName("iv")]
        public decimal? Iv { get; set; }

        /// <summary>
        /// ["<c>liquidation</c>"] Liquidation
        /// </summary>
        [JsonPropertyName("liquidation")]
        public CoinbaseDerivativesLiquidationSide? Liquidation { get; set; }

        /// <summary>
        /// ["<c>mark_price</c>"] Mark Price
        /// </summary>
        [JsonPropertyName("mark_price")]
        public decimal? MarkPrice { get; set; }

        /// <summary>
        /// ["<c>price</c>"] Price
        /// </summary>
        [JsonPropertyName("price")]
        public decimal? Price { get; set; }

        /// <summary>
        /// ["<c>starbase_match_id</c>"] Starbase Match Id
        /// </summary>
        [JsonPropertyName("starbase_match_id")]
        public long? StarbaseMatchId { get; set; }

        /// <summary>
        /// ["<c>starbase_timestamp</c>"] Starbase Time
        /// </summary>
        [JsonPropertyName("starbase_timestamp")]
        public DateTime? StarbaseTime { get; set; }

        /// <summary>
        /// ["<c>tick_direction</c>"] Tick Direction
        /// </summary>
        [JsonPropertyName("tick_direction")]
        public long? TickDirection { get; set; }

        /// <summary>
        /// ["<c>timestamp</c>"] Timestamp
        /// </summary>
        [JsonPropertyName("timestamp")]
        public DateTime? Timestamp { get; set; }

        /// <summary>
        /// ["<c>trade_id</c>"] Trade Id
        /// </summary>
        [JsonPropertyName("trade_id")]
        public string TradeId { get; set; } = string.Empty;

        /// <summary>
        /// ["<c>trade_seq</c>"] Sequence Number
        /// </summary>
        [JsonPropertyName("trade_seq")]
        public long? SequenceNumber { get; set; }
    }
}
