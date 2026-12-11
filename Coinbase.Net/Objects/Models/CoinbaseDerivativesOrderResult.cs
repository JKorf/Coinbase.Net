using System.Text.Json.Serialization;

namespace Coinbase.Net.Objects.Models
{
    /// <summary>
    /// Global Derivatives order result
    /// </summary>
    public record CoinbaseDerivativesOrderResult
    {
        /// <summary>
        /// ["<c>order</c>"] Order
        /// </summary>
        [JsonPropertyName("order")]
        public CoinbaseDerivativesOrder? Order { get; set; }

        /// <summary>
        /// ["<c>trades</c>"] Trades
        /// </summary>
        [JsonPropertyName("trades")]
        public CoinbaseDerivativesUserTrade[] Trades { get; set; } = [];
    }
}
