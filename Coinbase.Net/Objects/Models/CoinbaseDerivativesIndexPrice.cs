using System.Text.Json.Serialization;

namespace Coinbase.Net.Objects.Models
{
    /// <summary>
    /// Global Derivatives index price
    /// </summary>
    public record CoinbaseDerivativesIndexPrice
    {
        /// <summary>
        /// ["<c>estimated_delivery_price</c>"] Estimated Delivery Price
        /// </summary>
        [JsonPropertyName("estimated_delivery_price")]
        public decimal? EstimatedDeliveryPrice { get; set; }

        /// <summary>
        /// ["<c>index_price</c>"] Index Price
        /// </summary>
        [JsonPropertyName("index_price")]
        public decimal? IndexPrice { get; set; }
    }
}
