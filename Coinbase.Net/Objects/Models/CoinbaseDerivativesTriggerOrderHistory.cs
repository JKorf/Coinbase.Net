using System.Text.Json.Serialization;

namespace Coinbase.Net.Objects.Models
{
    /// <summary>
    /// Global Derivatives trigger order history
    /// </summary>
    public record CoinbaseDerivativesTriggerOrderHistory
    {
        /// <summary>
        /// ["<c>continuation</c>"] Continuation
        /// </summary>
        [JsonPropertyName("continuation")]
        public string? Continuation { get; set; }

        /// <summary>
        /// ["<c>entries</c>"] Entries
        /// </summary>
        [JsonPropertyName("entries")]
        public CoinbaseDerivativesTriggerOrderHistoryRecord[]? Entries { get; set; }
    }
}
