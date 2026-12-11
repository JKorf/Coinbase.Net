using System.Text.Json.Serialization;

namespace Coinbase.Net.Objects.Models
{
    /// <summary>
    /// Global Derivatives delivery price
    /// </summary>
    public record CoinbaseDerivativesDeliveryPrice
    {
        /// <summary>
        /// ["<c>date</c>"] Date
        /// </summary>
        [JsonPropertyName("date")]
        public string Date { get; set; } = string.Empty;

        /// <summary>
        /// ["<c>delivery_price</c>"] Delivery Price
        /// </summary>
        [JsonPropertyName("delivery_price")]
        public decimal? DeliveryPrice { get; set; }
    }
}
