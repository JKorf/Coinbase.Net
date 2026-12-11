using System.Text.Json.Serialization;

namespace Coinbase.Net.Objects.Models
{
    /// <summary>
    /// Global Derivatives subaccount details
    /// </summary>
    public record CoinbaseDerivativesSubaccountDetails
    {
        /// <summary>
        /// ["<c>open_orders</c>"] Open Orders
        /// </summary>
        [JsonPropertyName("open_orders")]
        public CoinbaseDerivativesOrder[]? OpenOrders { get; set; }

        /// <summary>
        /// ["<c>positions</c>"] Positions
        /// </summary>
        [JsonPropertyName("positions")]
        public CoinbaseDerivativesPosition[] Positions { get; set; } = [];

        /// <summary>
        /// ["<c>uid</c>"] Uid
        /// </summary>
        [JsonPropertyName("uid")]
        public long? Uid { get; set; }
    }
}
