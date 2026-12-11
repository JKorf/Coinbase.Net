using System.Text.Json.Serialization;

namespace Coinbase.Net.Objects.Models
{
    /// <summary>
    /// Global Derivatives combo leg prices
    /// </summary>
    public record CoinbaseDerivativesComboLegPrices
    {
        /// <summary>
        /// ["<c>amount</c>"] Quantity
        /// </summary>
        [JsonPropertyName("amount")]
        public decimal? Quantity { get; set; }

        /// <summary>
        /// ["<c>legs</c>"] Legs
        /// </summary>
        [JsonPropertyName("legs")]
        public CoinbaseDerivativesComboLegPrice[]? Legs { get; set; }
    }
}
