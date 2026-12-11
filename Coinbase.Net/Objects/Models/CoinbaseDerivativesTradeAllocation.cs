using System.Text.Json.Serialization;

namespace Coinbase.Net.Objects.Models
{
    /// <summary>
    /// Global Derivatives trade allocation
    /// </summary>
    public record CoinbaseDerivativesTradeAllocation
    {
        /// <summary>
        /// ["<c>amount</c>"] Quantity
        /// </summary>
        [JsonPropertyName("amount")]
        public decimal? Quantity { get; set; }

        /// <summary>
        /// ["<c>client_info</c>"] Client Info
        /// </summary>
        [JsonPropertyName("client_info")]
        public CoinbaseDerivativesTradeAllocationClientInfo? ClientInfo { get; set; }

        /// <summary>
        /// ["<c>fee</c>"] Fee
        /// </summary>
        [JsonPropertyName("fee")]
        public decimal? Fee { get; set; }

        /// <summary>
        /// ["<c>user_id</c>"] User Id
        /// </summary>
        [JsonPropertyName("user_id")]
        public long? UserId { get; set; }
    }
}
