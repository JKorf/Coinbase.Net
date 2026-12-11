using System.Text.Json.Serialization;

namespace Coinbase.Net.Objects.Models
{
    /// <summary>
    /// Global Derivatives order margin
    /// </summary>
    public record CoinbaseDerivativesOrderMargin
    {
        /// <summary>
        /// ["<c>initial_margin</c>"] Initial Margin
        /// </summary>
        [JsonPropertyName("initial_margin")]
        public decimal? InitialMargin { get; set; }

        /// <summary>
        /// ["<c>initial_margin_currency</c>"] Initial Margin Asset
        /// </summary>
        [JsonPropertyName("initial_margin_currency")]
        public string? InitialMarginAsset { get; set; }

        /// <summary>
        /// ["<c>order_id</c>"] Order Id
        /// </summary>
        [JsonPropertyName("order_id")]
        public string OrderId { get; set; } = string.Empty;
    }
}
