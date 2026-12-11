using System.Text.Json.Serialization;

namespace Coinbase.Net.Objects.Models
{
    /// <summary>
    /// Global Derivatives server status
    /// </summary>
    public record CoinbaseDerivativesServerStatus
    {
        /// <summary>
        /// ["<c>locked</c>"] Locked
        /// </summary>
        [JsonPropertyName("locked")]
        public string Locked { get; set; } = string.Empty;

        /// <summary>
        /// ["<c>locked_indices</c>"] Locked Indices
        /// </summary>
        [JsonPropertyName("locked_indices")]
        public string[]? LockedIndices { get; set; }
    }
}
