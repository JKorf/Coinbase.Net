using System.Text.Json.Serialization;

namespace Coinbase.Net.Objects.Models
{
    /// <summary>
    /// Global Derivatives trade page
    /// </summary>
    public record CoinbaseDerivativesTradePage
    {
        /// <summary>
        /// ["<c>has_more</c>"] Has More
        /// </summary>
        [JsonPropertyName("has_more")]
        public bool? HasMore { get; set; }

        /// <summary>
        /// ["<c>trades</c>"] Trades
        /// </summary>
        [JsonPropertyName("trades")]
        public CoinbaseDerivativesPublicTrade[] Trades { get; set; } = [];
    }
}
