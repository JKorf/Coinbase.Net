using Coinbase.Net.Enums;
using System;
using System.Text.Json.Serialization;

namespace Coinbase.Net.Objects.Models
{
    /// <summary>
    /// Global Derivatives user trade
    /// </summary>
    public record CoinbaseDerivativesUserTrade
    {
        /// <summary>
        /// ["<c>advanced</c>"] Advanced
        /// </summary>
        [JsonPropertyName("advanced")]
        public CoinbaseDerivativesAdvancedOrderPriceType? Advanced { get; set; }

        /// <summary>
        /// ["<c>amount</c>"] Quantity
        /// </summary>
        [JsonPropertyName("amount")]
        public decimal? Quantity { get; set; }

        /// <summary>
        /// ["<c>api</c>"] Api
        /// </summary>
        [JsonPropertyName("api")]
        public bool? Api { get; set; }

        /// <summary>
        /// ["<c>block_rfq_id</c>"] Block Rfq Id
        /// </summary>
        [JsonPropertyName("block_rfq_id")]
        public long? BlockRfqId { get; set; }

        /// <summary>
        /// ["<c>block_rfq_quote_id</c>"] Block Rfq Quote Id
        /// </summary>
        [JsonPropertyName("block_rfq_quote_id")]
        public long? BlockRfqQuoteId { get; set; }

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
        /// ["<c>fee</c>"] Fee
        /// </summary>
        [JsonPropertyName("fee")]
        public decimal? Fee { get; set; }

        /// <summary>
        /// ["<c>fee_currency</c>"] Fee Asset
        /// </summary>
        [JsonPropertyName("fee_currency")]
        public string FeeAsset { get; set; } = string.Empty;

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
        /// ["<c>isolated</c>"] Isolated
        /// </summary>
        [JsonPropertyName("isolated")]
        public bool? Isolated { get; set; }

        /// <summary>
        /// ["<c>iv</c>"] Iv
        /// </summary>
        [JsonPropertyName("iv")]
        public decimal? Iv { get; set; }

        /// <summary>
        /// ["<c>label</c>"] Label
        /// </summary>
        [JsonPropertyName("label")]
        public string? Label { get; set; }

        /// <summary>
        /// ["<c>legs</c>"] Legs
        /// </summary>
        [JsonPropertyName("legs")]
        public CoinbaseDerivativesUserTrade[]? Legs { get; set; }

        /// <summary>
        /// ["<c>liquidation</c>"] Liquidation
        /// </summary>
        [JsonPropertyName("liquidation")]
        public CoinbaseDerivativesLiquidationSide? Liquidation { get; set; }

        /// <summary>
        /// ["<c>liquidity</c>"] Liquidity
        /// </summary>
        [JsonPropertyName("liquidity")]
        public CoinbaseDerivativesTradeLiquidity? Liquidity { get; set; }

        /// <summary>
        /// ["<c>main_uid</c>"] Main Uid
        /// </summary>
        [JsonPropertyName("main_uid")]
        public long? MainUid { get; set; }

        /// <summary>
        /// ["<c>mark_price</c>"] Mark Price
        /// </summary>
        [JsonPropertyName("mark_price")]
        public decimal? MarkPrice { get; set; }

        /// <summary>
        /// ["<c>matching_id</c>"] Matching Id
        /// </summary>
        [JsonPropertyName("matching_id")]
        public string MatchingId { get; set; } = string.Empty;

        /// <summary>
        /// ["<c>mmp</c>"] Mmp
        /// </summary>
        [JsonPropertyName("mmp")]
        public bool? Mmp { get; set; }

        /// <summary>
        /// ["<c>order_id</c>"] Order Id
        /// </summary>
        [JsonPropertyName("order_id")]
        public string OrderId { get; set; } = string.Empty;

        /// <summary>
        /// ["<c>order_type</c>"] Order Type
        /// </summary>
        [JsonPropertyName("order_type")]
        public CoinbaseDerivativesUserTradeOrderType? OrderType { get; set; }

        /// <summary>
        /// ["<c>original_order_type</c>"] Original Order Type
        /// </summary>
        [JsonPropertyName("original_order_type")]
        public CoinbaseDerivativesOriginalOrderType? OriginalOrderType { get; set; }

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
        /// ["<c>profit_loss</c>"] Profit Loss
        /// </summary>
        [JsonPropertyName("profit_loss")]
        public decimal? ProfitLoss { get; set; }

        /// <summary>
        /// ["<c>quote_id</c>"] Quote Id
        /// </summary>
        [JsonPropertyName("quote_id")]
        public string? QuoteId { get; set; }

        /// <summary>
        /// ["<c>quote_set_id</c>"] Quote Set Id
        /// </summary>
        [JsonPropertyName("quote_set_id")]
        public string? QuoteSetId { get; set; }

        /// <summary>
        /// ["<c>reduce_only</c>"] Reduce Only
        /// </summary>
        [JsonPropertyName("reduce_only")]
        public bool? ReduceOnly { get; set; }

        /// <summary>
        /// ["<c>risk_reducing</c>"] Risk Reducing
        /// </summary>
        [JsonPropertyName("risk_reducing")]
        public bool? RiskReducing { get; set; }

        /// <summary>
        /// ["<c>starbase_client_order_id</c>"] Starbase Client Order Id
        /// </summary>
        [JsonPropertyName("starbase_client_order_id")]
        public string? StarbaseClientOrderId { get; set; }

        /// <summary>
        /// ["<c>starbase_match_id</c>"] Starbase Match Id
        /// </summary>
        [JsonPropertyName("starbase_match_id")]
        public long? StarbaseMatchId { get; set; }

        /// <summary>
        /// ["<c>starbase_order_id</c>"] Starbase Order Id
        /// </summary>
        [JsonPropertyName("starbase_order_id")]
        public long? StarbaseOrderId { get; set; }

        /// <summary>
        /// ["<c>starbase_timestamp</c>"] Starbase Time
        /// </summary>
        [JsonPropertyName("starbase_timestamp")]
        public DateTime? StarbaseTime { get; set; }

        /// <summary>
        /// ["<c>state</c>"] State
        /// </summary>
        [JsonPropertyName("state")]
        public CoinbaseDerivativesTradeStatus? State { get; set; }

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
        /// ["<c>trade_allocations</c>"] Trade Allocations
        /// </summary>
        [JsonPropertyName("trade_allocations")]
        public CoinbaseDerivativesTradeAllocation[]? TradeAllocations { get; set; }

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

        /// <summary>
        /// ["<c>underlying_price</c>"] Underlying Price
        /// </summary>
        [JsonPropertyName("underlying_price")]
        public decimal? UnderlyingPrice { get; set; }

        /// <summary>
        /// ["<c>user_id</c>"] User Id
        /// </summary>
        [JsonPropertyName("user_id")]
        public long? UserId { get; set; }
    }
}
