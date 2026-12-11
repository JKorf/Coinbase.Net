using Coinbase.Net.Enums;
using System.Text.Json.Serialization;

namespace Coinbase.Net.Objects.Models
{
    /// <summary>
    /// Global Derivatives combo leg request
    /// </summary>
    public record CoinbaseDerivativesComboLegRequest
    {
        /// <summary>
        /// Quantity
        /// </summary>
        [JsonPropertyName("amount")]
        public decimal? Quantity { get; set; }

        /// <summary>
        /// Direction
        /// </summary>
        [JsonPropertyName("direction")]
        public CoinbaseDerivativesOrderSide? Direction { get; set; }

        /// <summary>
        /// Symbol
        /// </summary>
        [JsonPropertyName("instrument_name")]
        public string? Symbol { get; set; }
    }
}
