using Coinbase.Net.Enums;
using System.Text.Json.Serialization;

namespace Coinbase.Net.Objects.Models
{
    /// <summary>
    /// Global Derivatives combo leg price
    /// </summary>
    public record CoinbaseDerivativesComboLegPrice
    {
        /// <summary>
        /// ["<c>direction</c>"] Direction
        /// </summary>
        [JsonPropertyName("direction")]
        public CoinbaseDerivativesOrderSide? Direction { get; set; }

        /// <summary>
        /// ["<c>instrument_name</c>"] Symbol
        /// </summary>
        [JsonPropertyName("instrument_name")]
        public string? Symbol { get; set; }

        /// <summary>
        /// ["<c>price</c>"] Price
        /// </summary>
        [JsonPropertyName("price")]
        public decimal? Price { get; set; }

        /// <summary>
        /// ["<c>ratio</c>"] Ratio
        /// </summary>
        [JsonPropertyName("ratio")]
        public long? Ratio { get; set; }
    }
}
