using System.Text.Json.Serialization;

namespace Coinbase.Net.Objects.Models
{
    /// <summary>
    /// Global Derivatives delivery price page
    /// </summary>
    public record CoinbaseDerivativesDeliveryPricePage
    {
        /// <summary>
        /// ["<c>data</c>"] Data
        /// </summary>
        [JsonPropertyName("data")]
        public CoinbaseDerivativesDeliveryPrice[] Data { get; set; } = [];

        /// <summary>
        /// ["<c>records_total</c>"] Records Total
        /// </summary>
        [JsonPropertyName("records_total")]
        public decimal? RecordsTotal { get; set; }
    }
}
