using System.Text.Json.Serialization;

namespace Coinbase.Net.Objects.Models
{
    /// <summary>
    /// Global Derivatives trade allocation client info
    /// </summary>
    public record CoinbaseDerivativesTradeAllocationClientInfo
    {
        /// <summary>
        /// ["<c>client_id</c>"] Client Id
        /// </summary>
        [JsonPropertyName("client_id")]
        public long? ClientId { get; set; }

        /// <summary>
        /// ["<c>client_link_id</c>"] Client Link Id
        /// </summary>
        [JsonPropertyName("client_link_id")]
        public long? ClientLinkId { get; set; }

        /// <summary>
        /// ["<c>name</c>"] Name
        /// </summary>
        [JsonPropertyName("name")]
        public string? Name { get; set; }
    }
}
