using System.Text.Json.Serialization;

namespace Coinbase.Net.Objects.Models
{
    /// <summary>
    /// Global Derivatives portfolio balance and risk update
    /// </summary>
    public record CoinbaseDerivativesPortfolioUpdate : CoinbaseDerivativesAssetSummary
    {
        /// <summary>
        /// ["<c>user_id</c>"] User ID of the account that changed
        /// </summary>
        [JsonPropertyName("user_id")]
        public long? UserId { get; set; }

        /// <summary>
        /// ["<c>main_uid</c>"] Main account user ID
        /// </summary>
        [JsonPropertyName("main_uid")]
        public long? MainUserId { get; set; }
    }
}
