using System.Text.Json.Serialization;

namespace Coinbase.Net.Objects.Models
{
    /// <summary>
    /// Global Derivatives risk profile
    /// </summary>
    public record CoinbaseDerivativesRiskProfile
    {
        /// <summary>
        /// ["<c>max_leverage</c>"] Max Leverage
        /// </summary>
        [JsonPropertyName("max_leverage")]
        public decimal? MaxLeverage { get; set; }

        /// <summary>
        /// ["<c>portfolio_margining_allowed</c>"] Portfolio Margining Allowed
        /// </summary>
        [JsonPropertyName("portfolio_margining_allowed")]
        public bool? PortfolioMarginingAllowed { get; set; }

        /// <summary>
        /// ["<c>short_option_allowed</c>"] Short Option Allowed
        /// </summary>
        [JsonPropertyName("short_option_allowed")]
        public bool? ShortOptionAllowed { get; set; }
    }
}
