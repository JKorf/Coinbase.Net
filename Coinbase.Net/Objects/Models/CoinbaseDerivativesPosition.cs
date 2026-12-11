using Coinbase.Net.Enums;
using System.Text.Json.Serialization;

namespace Coinbase.Net.Objects.Models
{
    /// <summary>
    /// Global Derivatives position
    /// </summary>
    public record CoinbaseDerivativesPosition
    {
        /// <summary>
        /// ["<c>average_price</c>"] Average Price
        /// </summary>
        [JsonPropertyName("average_price")]
        public decimal? AveragePrice { get; set; }

        /// <summary>
        /// ["<c>average_price_usd</c>"] Average Price Usd
        /// </summary>
        [JsonPropertyName("average_price_usd")]
        public decimal? AveragePriceUsd { get; set; }

        /// <summary>
        /// ["<c>delta</c>"] Delta
        /// </summary>
        [JsonPropertyName("delta")]
        public decimal? Delta { get; set; }

        /// <summary>
        /// ["<c>direction</c>"] Direction
        /// </summary>
        [JsonPropertyName("direction")]
        public CoinbaseDerivativesPositionDirection Direction { get; set; }

        /// <summary>
        /// ["<c>floating_profit_loss</c>"] Unrealized Pnl
        /// </summary>
        [JsonPropertyName("floating_profit_loss")]
        public decimal? UnrealizedPnl { get; set; }

        /// <summary>
        /// ["<c>floating_profit_loss_usd</c>"] Unrealized Pnl Usd
        /// </summary>
        [JsonPropertyName("floating_profit_loss_usd")]
        public decimal? UnrealizedPnlUsd { get; set; }

        /// <summary>
        /// ["<c>gamma</c>"] Gamma
        /// </summary>
        [JsonPropertyName("gamma")]
        public decimal? Gamma { get; set; }

        /// <summary>
        /// ["<c>index_price</c>"] Index Price
        /// </summary>
        [JsonPropertyName("index_price")]
        public decimal? IndexPrice { get; set; }

        /// <summary>
        /// ["<c>initial_margin</c>"] Initial Margin
        /// </summary>
        [JsonPropertyName("initial_margin")]
        public decimal? InitialMargin { get; set; }

        /// <summary>
        /// ["<c>instrument_name</c>"] Symbol
        /// </summary>
        [JsonPropertyName("instrument_name")]
        public string Symbol { get; set; } = string.Empty;

        /// <summary>
        /// ["<c>interest_value</c>"] Interest Value
        /// </summary>
        [JsonPropertyName("interest_value")]
        public decimal? InterestValue { get; set; }

        /// <summary>
        /// ["<c>isolated</c>"] Isolated
        /// </summary>
        [JsonPropertyName("isolated")]
        public bool? Isolated { get; set; }

        /// <summary>
        /// ["<c>kind</c>"] Kind
        /// </summary>
        [JsonPropertyName("kind")]
        public CoinbaseDerivativesInstrumentKind Kind { get; set; }

        /// <summary>
        /// ["<c>leverage</c>"] Leverage
        /// </summary>
        [JsonPropertyName("leverage")]
        public long? Leverage { get; set; }

        /// <summary>
        /// ["<c>main_uid</c>"] Main User Id
        /// </summary>
        [JsonPropertyName("main_uid")]
        public long? MainUserId { get; set; }

        /// <summary>
        /// ["<c>maintenance_margin</c>"] Maintenance Margin
        /// </summary>
        [JsonPropertyName("maintenance_margin")]
        public decimal? MaintenanceMargin { get; set; }

        /// <summary>
        /// ["<c>mark_price</c>"] Mark Price
        /// </summary>
        [JsonPropertyName("mark_price")]
        public decimal? MarkPrice { get; set; }

        /// <summary>
        /// ["<c>realized_funding</c>"] Realized Funding
        /// </summary>
        [JsonPropertyName("realized_funding")]
        public decimal? RealizedFunding { get; set; }

        /// <summary>
        /// ["<c>realized_profit_loss</c>"] Realized Pnl
        /// </summary>
        [JsonPropertyName("realized_profit_loss")]
        public decimal? RealizedPnl { get; set; }

        /// <summary>
        /// ["<c>settlement_price</c>"] Settlement Price
        /// </summary>
        [JsonPropertyName("settlement_price")]
        public decimal? SettlementPrice { get; set; }

        /// <summary>
        /// ["<c>size</c>"] Quantity
        /// </summary>
        [JsonPropertyName("size")]
        public decimal Quantity { get; set; }

        /// <summary>
        /// ["<c>size_currency</c>"] Quantity In Base Asset
        /// </summary>
        [JsonPropertyName("size_currency")]
        public decimal? QuantityInBaseAsset { get; set; }

        /// <summary>
        /// ["<c>theta</c>"] Theta
        /// </summary>
        [JsonPropertyName("theta")]
        public decimal? Theta { get; set; }

        /// <summary>
        /// ["<c>total_profit_loss</c>"] Total Pnl
        /// </summary>
        [JsonPropertyName("total_profit_loss")]
        public decimal? TotalPnl { get; set; }

        /// <summary>
        /// ["<c>user_id</c>"] User Id
        /// </summary>
        [JsonPropertyName("user_id")]
        public long? UserId { get; set; }

        /// <summary>
        /// ["<c>vega</c>"] Vega
        /// </summary>
        [JsonPropertyName("vega")]
        public decimal? Vega { get; set; }

        /// <summary>
        /// ["<c>estimated_liquidation_price</c>"] Estimated Liquidation Price
        /// </summary>
        [JsonPropertyName("estimated_liquidation_price")]
        public decimal? EstimatedLiquidationPrice { get; set; }

        /// <summary>
        /// ["<c>open_orders_margin</c>"] Open Orders Margin
        /// </summary>
        [JsonPropertyName("open_orders_margin")]
        public decimal? OpenOrdersMargin { get; set; }
    }
}
