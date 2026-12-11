using System.Text.Json.Serialization;

namespace Coinbase.Net.Objects.Models
{
    /// <summary>
    /// Portfolio margin availability and order limits
    /// </summary>
    public record CoinbaseDerivativesPortfolioMarginParameters
    {
        /// <summary>
        /// ["<c>enabled</c>"] Whether portfolio margin is enabled
        /// </summary>
        [JsonPropertyName("enabled")]
        public bool Enabled { get; set; }

        /// <summary>
        /// ["<c>max_total_open_orders</c>"] Maximum aggregate number of open derivatives orders
        /// </summary>
        [JsonPropertyName("max_total_open_orders")]
        public int? MaxTotalOpenOrders { get; set; }

        /// <summary>
        /// ["<c>max_future_open_orders</c>"] Maximum number of open futures orders
        /// </summary>
        [JsonPropertyName("max_future_open_orders")]
        public int? MaxFutureOpenOrders { get; set; }

        /// <summary>
        /// ["<c>max_option_open_orders</c>"] Maximum number of open option orders
        /// </summary>
        [JsonPropertyName("max_option_open_orders")]
        public int? MaxOptionOpenOrders { get; set; }

        /// <summary>
        /// ["<c>max_future_open_orders_size</c>"] Maximum aggregate quantity of open futures orders
        /// </summary>
        [JsonPropertyName("max_future_open_orders_size")]
        public decimal? MaxFutureOpenOrderQuantity { get; set; }

        /// <summary>
        /// ["<c>max_option_open_orders_size</c>"] Maximum aggregate quantity of open option orders in contracts
        /// </summary>
        [JsonPropertyName("max_option_open_orders_size")]
        public decimal? MaxOptionOpenOrderQuantity { get; set; }

        /// <summary>
        /// ["<c>max_risk_reducing_orders</c>"] Maximum number of risk-reducing orders
        /// </summary>
        [JsonPropertyName("max_risk_reducing_orders")]
        public int? MaxRiskReducingOrders { get; set; }
    }
}
