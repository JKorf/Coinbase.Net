using Coinbase.Net.Converters;
using System.Text.Json.Serialization;

namespace Coinbase.Net.Objects.Models
{
    /// <summary>
    /// Page of historical orders
    /// </summary>
    [JsonConverter(typeof(CoinbaseDerivativesOrderHistoryConverter))]
    public record CoinbaseDerivativesOrderHistory
    {
        /// <summary>
        /// ["<c>orders</c>"] Orders in the response
        /// </summary>
        [JsonPropertyName("orders")]
        public CoinbaseDerivativesOrder[] Orders { get; set; } = [];

        /// <summary>
        /// ["<c>continuation</c>"] Token for the next page when continuation was requested
        /// </summary>
        [JsonPropertyName("continuation")]
        public string? Continuation { get; set; }
    }
}
