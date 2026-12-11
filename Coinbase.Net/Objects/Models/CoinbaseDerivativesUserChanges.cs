using System.Text.Json.Serialization;

namespace Coinbase.Net.Objects.Models
{
    /// <summary>
    /// Combined order, fill, and position updates
    /// </summary>
    public record CoinbaseDerivativesUserChanges
    {
        /// <summary>
        /// ["<c>instrument_name</c>"] Symbol
        /// </summary>
        [JsonPropertyName("instrument_name")]
        public string? Symbol { get; set; }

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

        /// <summary>
        /// ["<c>isolated</c>"] Whether these changes are from an isolated-margin subaccount
        /// </summary>
        [JsonPropertyName("isolated")]
        public bool? Isolated { get; set; }

        /// <summary>
        /// ["<c>trades</c>"] User trades
        /// </summary>
        [JsonPropertyName("trades")]
        public CoinbaseDerivativesUserTrade[] Trades { get; set; } = [];

        /// <summary>
        /// ["<c>orders</c>"] Order changes
        /// </summary>
        [JsonPropertyName("orders")]
        public CoinbaseDerivativesOrder[] Orders { get; set; } = [];

        /// <summary>
        /// ["<c>positions</c>"] Position changes
        /// </summary>
        [JsonPropertyName("positions")]
        public CoinbaseDerivativesPosition[] Positions { get; set; } = [];
    }
}
