using System.Text.Json.Serialization;

namespace Coinbase.Net.Objects.Models
{
    /// <summary>
    /// Global Derivatives tick size step
    /// </summary>
    public record CoinbaseDerivativesTickSizeStep
    {
        /// <summary>
        /// ["<c>above_price</c>"] Above Price
        /// </summary>
        [JsonPropertyName("above_price")]
        public decimal? AbovePrice { get; set; }

        /// <summary>
        /// ["<c>tick_size</c>"] Tick Size
        /// </summary>
        [JsonPropertyName("tick_size")]
        public decimal? TickSize { get; set; }
    }
}
