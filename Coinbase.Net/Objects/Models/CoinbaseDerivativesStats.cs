using System.Text.Json.Serialization;

namespace Coinbase.Net.Objects.Models
{
    /// <summary>
    /// Global Derivatives stats
    /// </summary>
    public record CoinbaseDerivativesStats
    {
        /// <summary>
        /// ["<c>high</c>"] High
        /// </summary>
        [JsonPropertyName("high")]
        public decimal? High { get; set; }

        /// <summary>
        /// ["<c>low</c>"] Low
        /// </summary>
        [JsonPropertyName("low")]
        public decimal? Low { get; set; }

        /// <summary>
        /// ["<c>price_change</c>"] Price Change
        /// </summary>
        [JsonPropertyName("price_change")]
        public decimal? PriceChange { get; set; }

        /// <summary>
        /// ["<c>volume</c>"] Quantity
        /// </summary>
        [JsonPropertyName("volume")]
        public decimal? Quantity { get; set; }

        /// <summary>
        /// ["<c>volume_usd</c>"] Quantity Usd
        /// </summary>
        [JsonPropertyName("volume_usd")]
        public decimal? QuantityUsd { get; set; }

        /// <summary>
        /// ["<c>volume_notional</c>"] Trading quantity in the quote asset
        /// </summary>
        [JsonPropertyName("volume_notional")]
        public decimal? NotionalQuantity { get; set; }
    }
}
