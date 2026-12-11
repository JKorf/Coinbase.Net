using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Coinbase.Net.Objects.Models
{
    /// <summary>
    /// Portfolio margin simulation output
    /// </summary>
    public record CoinbaseDerivativesPortfolioMarginSimulation
    {
        /// <summary>
        /// ["<c>model_params</c>"] Portfolio margin model configuration
        /// </summary>
        [JsonPropertyName("model_params")]
        public JsonElement? ModelParameters { get; set; }

        /// <summary>
        /// ["<c>aggregated_risk_vectors</c>"] Risk scenarios by portfolio bucket
        /// </summary>
        [JsonPropertyName("aggregated_risk_vectors")]
        public Dictionary<string, CoinbaseDerivativesRiskVector>? AggregatedRiskVectors { get; set; }

        /// <summary>
        /// ["<c>initial_risk_vectors</c>"] Initial risk scenarios by symbol
        /// </summary>
        [JsonPropertyName("initial_risk_vectors")]
        public Dictionary<string, CoinbaseDerivativesRiskVector>? InitialRiskVectors { get; set; }

        /// <summary>
        /// ["<c>margins</c>"] Simulated margins by asset
        /// </summary>
        [JsonPropertyName("margins")]
        public Dictionary<string, CoinbaseDerivativesSimulatedMargin>? Margins { get; set; }

        /// <summary>
        /// ["<c>portfolio</c>"] Portfolio included in the simulation
        /// </summary>
        [JsonPropertyName("portfolio")]
        public JsonElement? Portfolio { get; set; }

        /// <summary>
        /// ["<c>index_price</c>"] Index prices used in the simulation
        /// </summary>
        [JsonPropertyName("index_price")]
        public Dictionary<string, decimal>? IndexPrices { get; set; }

        /// <summary>
        /// ["<c>ticker</c>"] Prices used for each symbol
        /// </summary>
        [JsonPropertyName("ticker")]
        public Dictionary<string, CoinbaseDerivativesSimulationTicker>? Tickers { get; set; }
    }

    /// <summary>
    /// Risk vector across portfolio margin scenarios
    /// </summary>
    public record CoinbaseDerivativesRiskVector
    {
        /// <summary>
        /// ["<c>standard</c>"] Standard
        /// </summary>
        [JsonPropertyName("standard")]
        public decimal[]? Standard { get; set; }

        /// <summary>
        /// ["<c>extended</c>"] Extended
        /// </summary>
        [JsonPropertyName("extended")]
        public decimal[]? Extended { get; set; }
    }

    /// <summary>
    /// Simulated margin and calculation details
    /// </summary>
    public record CoinbaseDerivativesSimulatedMargin
    {
        /// <summary>
        /// ["<c>initial_margin</c>"] Initial margin
        /// </summary>
        [JsonPropertyName("initial_margin")]
        public decimal? InitialMargin { get; set; }

        /// <summary>
        /// ["<c>maintenance_margin</c>"] Maintenance margin
        /// </summary>
        [JsonPropertyName("maintenance_margin")]
        public decimal? MaintenanceMargin { get; set; }

        /// <summary>
        /// ["<c>initial_margin_details</c>"] Initial margin details
        /// </summary>
        [JsonPropertyName("initial_margin_details")]
        public JsonElement? InitialMarginDetails { get; set; }
    }

    /// <summary>
    /// Market prices used in the simulation
    /// </summary>
    public record CoinbaseDerivativesSimulationTicker
    {
        /// <summary>
        /// ["<c>mark_price</c>"] Mark price
        /// </summary>
        [JsonPropertyName("mark_price")]
        public decimal? MarkPrice { get; set; }

        /// <summary>
        /// ["<c>index_price</c>"] Index price
        /// </summary>
        [JsonPropertyName("index_price")]
        public decimal? IndexPrice { get; set; }
    }
}
