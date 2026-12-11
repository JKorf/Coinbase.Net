using System.Text.Json.Serialization;

namespace Coinbase.Net.Objects.Models
{
    /// <summary>
    /// Global Derivatives settlement page
    /// </summary>
    public record CoinbaseDerivativesSettlementPage
    {
        /// <summary>
        /// ["<c>continuation</c>"] Continuation
        /// </summary>
        [JsonPropertyName("continuation")]
        public string Continuation { get; set; } = string.Empty;

        /// <summary>
        /// ["<c>settlements</c>"] Settlements
        /// </summary>
        [JsonPropertyName("settlements")]
        public CoinbaseDerivativesSettlement[] Settlements { get; set; } = [];
    }
}
