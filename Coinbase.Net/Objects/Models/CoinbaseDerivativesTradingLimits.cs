using System.Text.Json.Serialization;

namespace Coinbase.Net.Objects.Models
{
    /// <summary>
    /// Global Derivatives trading limits
    /// </summary>
    public record CoinbaseDerivativesTradingLimits
    {
        /// <summary>
        /// ["<c>currency</c>"] Asset
        /// </summary>
        [JsonPropertyName("currency")]
        public string Asset { get; set; } = string.Empty;

        /// <summary>
        /// ["<c>max_future_open_orders</c>"] Max Future Open Orders
        /// </summary>
        [JsonPropertyName("max_future_open_orders")]
        public long? MaxFutureOpenOrders { get; set; }

        /// <summary>
        /// ["<c>max_future_open_orders_size</c>"] Max Future Open Orders Size
        /// </summary>
        [JsonPropertyName("max_future_open_orders_size")]
        public decimal? MaxFutureOpenOrdersSize { get; set; }

        /// <summary>
        /// ["<c>max_future_position_size</c>"] Max Future Position Size
        /// </summary>
        [JsonPropertyName("max_future_position_size")]
        public decimal? MaxFuturePositionSize { get; set; }

        /// <summary>
        /// ["<c>max_open_orders_in_instrument</c>"] Max Open Orders In Instrument
        /// </summary>
        [JsonPropertyName("max_open_orders_in_instrument")]
        public long? MaxOpenOrdersInInstrument { get; set; }

        /// <summary>
        /// ["<c>max_option_open_orders</c>"] Max Option Open Orders
        /// </summary>
        [JsonPropertyName("max_option_open_orders")]
        public long? MaxOptionOpenOrders { get; set; }

        /// <summary>
        /// ["<c>max_option_open_orders_size</c>"] Max Option Open Orders Size
        /// </summary>
        [JsonPropertyName("max_option_open_orders_size")]
        public decimal? MaxOptionOpenOrdersSize { get; set; }

        /// <summary>
        /// ["<c>max_risk_reducing_orders</c>"] Max Risk Reducing Orders
        /// </summary>
        [JsonPropertyName("max_risk_reducing_orders")]
        public long? MaxRiskReducingOrders { get; set; }

        /// <summary>
        /// ["<c>max_total_open_orders</c>"] Max Total Open Orders
        /// </summary>
        [JsonPropertyName("max_total_open_orders")]
        public long? MaxTotalOpenOrders { get; set; }

        /// <summary>
        /// ["<c>max_total_short_options_positions</c>"] Max Total Short Options Positions
        /// </summary>
        [JsonPropertyName("max_total_short_options_positions")]
        public decimal? MaxTotalShortOptionsPositions { get; set; }

        /// <summary>
        /// ["<c>portfolio_margining_enabled</c>"] Portfolio Margining Enabled
        /// </summary>
        [JsonPropertyName("portfolio_margining_enabled")]
        public bool? PortfolioMarginingEnabled { get; set; }
    }
}
