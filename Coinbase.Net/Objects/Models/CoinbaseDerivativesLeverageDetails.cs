using System.Text.Json.Serialization;

namespace Coinbase.Net.Objects.Models
{
    /// <summary>
    /// Custom and maximum leverage for a derivatives symbol
    /// </summary>
    public record CoinbaseDerivativesLeverageDetails
    {
        /// <summary>
        /// ["<c>instrument_name</c>"] Symbol
        /// </summary>
        [JsonRequired]
        [JsonPropertyName("instrument_name")]
        public string Symbol { get; set; } = string.Empty;

        /// <summary>
        /// ["<c>leverage</c>"] Custom leverage, or null when the default applies
        /// </summary>
        [JsonPropertyName("leverage")]
        public decimal? Leverage { get; set; }

        /// <summary>
        /// ["<c>max_leverage</c>"] Current maximum leverage
        /// </summary>
        [JsonRequired]
        [JsonPropertyName("max_leverage")]
        public decimal MaxLeverage { get; set; }
    }
}
