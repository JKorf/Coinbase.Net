using Coinbase.Net.Enums;
using CryptoExchange.Net.Converters.SystemTextJson;
using System.Globalization;
using System;
using System.Text.Json.Serialization;

namespace Coinbase.Net.Objects.Models
{
    /// <summary>
    /// Global Derivatives order
    /// </summary>
    public record CoinbaseDerivativesOrder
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
        /// ["<c>app_name</c>"] App Name
        /// </summary>
        [JsonPropertyName("app_name")]
        public string? AppName { get; set; }

        /// <summary>
        /// ["<c>auto_replaced</c>"] Auto Replaced
        /// </summary>
        [JsonPropertyName("auto_replaced")]
        public bool? AutoReplaced { get; set; }

        /// <summary>
        /// ["<c>average_price</c>"] Average Price
        /// </summary>
        [JsonPropertyName("average_price")]
        public decimal? AveragePrice { get; set; }

        /// <summary>
        /// ["<c>block_trade</c>"] Block Trade
        /// </summary>
        [JsonPropertyName("block_trade")]
        public bool? BlockTrade { get; set; }

        /// <summary>
        /// ["<c>cancel_reason</c>"] Cancel Reason
        /// </summary>
        [JsonPropertyName("cancel_reason")]
        public CoinbaseDerivativesOrderCancelReason? CancelReason { get; set; }

        /// <summary>
        /// ["<c>combo_order_id</c>"] Combo Order Id
        /// </summary>
        [JsonPropertyName("combo_order_id")]
        public string? ComboOrderId { get; set; }

        /// <summary>
        /// ["<c>contracts</c>"] Contract Quantity
        /// </summary>
        [JsonPropertyName("contracts")]
        public decimal? ContractQuantity { get; set; }

        /// <summary>
        /// ["<c>creation_timestamp</c>"] Create Time
        /// </summary>
        [JsonPropertyName("creation_timestamp")]
        public DateTime? CreateTime { get; set; }

        /// <summary>
        /// ["<c>direction</c>"] Direction
        /// </summary>
        [JsonPropertyName("direction")]
        public CoinbaseDerivativesOrderSide? Direction { get; set; }

        /// <summary>
        /// ["<c>display_amount</c>"] Display Quantity
        /// </summary>
        [JsonPropertyName("display_amount")]
        public decimal? DisplayQuantity { get; set; }

        /// <summary>
        /// ["<c>filled_amount</c>"] Filled Quantity
        /// </summary>
        [JsonPropertyName("filled_amount")]
        public decimal? FilledQuantity { get; set; }

        /// <summary>
        /// ["<c>implv</c>"] Implv
        /// </summary>
        [JsonPropertyName("implv")]
        public decimal? Implv { get; set; }

        /// <summary>
        /// ["<c>instrument_name</c>"] Symbol
        /// </summary>
        [JsonPropertyName("instrument_name")]
        public string Symbol { get; set; } = string.Empty;

        /// <summary>
        /// ["<c>is_liquidation</c>"] Is Liquidation
        /// </summary>
        [JsonPropertyName("is_liquidation")]
        public bool? IsLiquidation { get; set; }

        /// <summary>
        /// ["<c>is_primary_otoco</c>"] Is Primary Otoco
        /// </summary>
        [JsonPropertyName("is_primary_otoco")]
        public bool? IsPrimaryOtoco { get; set; }

        /// <summary>
        /// ["<c>is_rebalance</c>"] Is Rebalance
        /// </summary>
        [JsonPropertyName("is_rebalance")]
        public bool? IsRebalance { get; set; }

        /// <summary>
        /// ["<c>is_secondary_oto</c>"] Is Secondary Oto
        /// </summary>
        [JsonPropertyName("is_secondary_oto")]
        public bool? IsSecondaryOto { get; set; }

        /// <summary>
        /// ["<c>isolated</c>"] Isolated
        /// </summary>
        [JsonPropertyName("isolated")]
        public bool? Isolated { get; set; }

        /// <summary>
        /// ["<c>label</c>"] Label
        /// </summary>
        [JsonPropertyName("label")]
        public string Label { get; set; } = string.Empty;

        /// <summary>
        /// ["<c>last_update_timestamp</c>"] Update Time
        /// </summary>
        [JsonPropertyName("last_update_timestamp")]
        public DateTime? UpdateTime { get; set; }

        /// <summary>
        /// ["<c>main_uid</c>"] Main Uid
        /// </summary>
        [JsonPropertyName("main_uid")]
        public long? MainUid { get; set; }

        /// <summary>
        /// ["<c>mmp</c>"] Mmp
        /// </summary>
        [JsonPropertyName("mmp")]
        public bool? Mmp { get; set; }

        /// <summary>
        /// ["<c>mmp_cancelled</c>"] Mmp Cancelled
        /// </summary>
        [JsonPropertyName("mmp_cancelled")]
        public bool? MmpCancelled { get; set; }

        /// <summary>
        /// ["<c>mmp_group</c>"] Mmp Group
        /// </summary>
        [JsonPropertyName("mmp_group")]
        public string? MmpGroup { get; set; }

        /// <summary>
        /// ["<c>mobile</c>"] Mobile
        /// </summary>
        [JsonPropertyName("mobile")]
        public bool? Mobile { get; set; }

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
        public CoinbaseDerivativesOrderStatus? Status { get; set; }

        /// <summary>
        /// ["<c>order_type</c>"] Order Type
        /// </summary>
        [JsonPropertyName("order_type")]
        public CoinbaseDerivativesOrderType? OrderType { get; set; }

        /// <summary>
        /// ["<c>original_order_type</c>"] Original Order Type
        /// </summary>
        [JsonPropertyName("original_order_type")]
        public CoinbaseDerivativesOriginalOrderType? OriginalOrderType { get; set; }

        /// <summary>
        /// ["<c>oto_order_ids</c>"] Oto Order Ids
        /// </summary>
        [JsonPropertyName("oto_order_ids")]
        public string[]? OtoOrderIds { get; set; }

        /// <summary>
        /// ["<c>post_only</c>"] Post Only
        /// </summary>
        [JsonPropertyName("post_only")]
        public bool? PostOnly { get; set; }

        /// <summary>
        /// ["<c>price</c>"] Raw price, which may contain the market_price marker
        /// </summary>
        [JsonPropertyName("price")]
        [JsonConverter(typeof(NumberStringConverter))]
        public string? PriceValue { get; set; }

        /// <summary>
        /// Numeric order price when one is available
        /// </summary>
        [JsonIgnore]
        public decimal? Price => decimal.TryParse(PriceValue, NumberStyles.Float, CultureInfo.InvariantCulture, out var price) ? price : null;

        /// <summary>
        /// ["<c>primary_order_id</c>"] Primary Order Id
        /// </summary>
        [JsonPropertyName("primary_order_id")]
        public string? PrimaryOrderId { get; set; }

        /// <summary>
        /// ["<c>quote</c>"] Quote
        /// </summary>
        [JsonPropertyName("quote")]
        public bool? Quote { get; set; }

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
        /// ["<c>refresh_amount</c>"] Refresh Quantity
        /// </summary>
        [JsonPropertyName("refresh_amount")]
        public decimal? RefreshQuantity { get; set; }

        /// <summary>
        /// ["<c>reject_post_only</c>"] Reject Post Only
        /// </summary>
        [JsonPropertyName("reject_post_only")]
        public bool? RejectPostOnly { get; set; }

        /// <summary>
        /// ["<c>replaced</c>"] Replaced
        /// </summary>
        [JsonPropertyName("replaced")]
        public bool? Replaced { get; set; }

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
        /// ["<c>starbase_last_update_timestamp</c>"] Starbase Last Update Time
        /// </summary>
        [JsonPropertyName("starbase_last_update_timestamp")]
        public DateTime? StarbaseLastUpdateTime { get; set; }

        /// <summary>
        /// ["<c>starbase_order_id</c>"] Starbase Order Id
        /// </summary>
        [JsonPropertyName("starbase_order_id")]
        public long? StarbaseOrderId { get; set; }

        /// <summary>
        /// ["<c>time_in_force</c>"] Time In Force
        /// </summary>
        [JsonPropertyName("time_in_force")]
        public CoinbaseDerivativesTimeInForce? TimeInForce { get; set; }

        /// <summary>
        /// ["<c>trigger</c>"] Trigger
        /// </summary>
        [JsonPropertyName("trigger")]
        public CoinbaseDerivativesTriggerPriceType? Trigger { get; set; }

        /// <summary>
        /// ["<c>trigger_fill_condition</c>"] Trigger Fill Condition
        /// </summary>
        [JsonPropertyName("trigger_fill_condition")]
        public CoinbaseDerivativesTriggerFillCondition? TriggerFillCondition { get; set; }

        /// <summary>
        /// ["<c>trigger_offset</c>"] Trigger Offset
        /// </summary>
        [JsonPropertyName("trigger_offset")]
        public decimal? TriggerOffset { get; set; }

        /// <summary>
        /// ["<c>trigger_order_id</c>"] Trigger Order Id
        /// </summary>
        [JsonPropertyName("trigger_order_id")]
        public string? TriggerOrderId { get; set; }

        /// <summary>
        /// ["<c>trigger_price</c>"] Trigger Price
        /// </summary>
        [JsonPropertyName("trigger_price")]
        public decimal? TriggerPrice { get; set; }

        /// <summary>
        /// ["<c>trigger_reference_price</c>"] Trigger Reference Price
        /// </summary>
        [JsonPropertyName("trigger_reference_price")]
        public decimal? TriggerReferencePrice { get; set; }

        /// <summary>
        /// ["<c>triggered</c>"] Triggered
        /// </summary>
        [JsonPropertyName("triggered")]
        public bool? Triggered { get; set; }

        /// <summary>
        /// ["<c>usd</c>"] Usd
        /// </summary>
        [JsonPropertyName("usd")]
        public decimal? Usd { get; set; }

        /// <summary>
        /// ["<c>user_id</c>"] User Id
        /// </summary>
        [JsonPropertyName("user_id")]
        public long? UserId { get; set; }

        /// <summary>
        /// ["<c>web</c>"] Web
        /// </summary>
        [JsonPropertyName("web")]
        public bool? Web { get; set; }
    }
}
