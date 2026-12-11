using System.Text.Json.Serialization;

namespace Coinbase.Net.Objects.Models
{
    /// <summary>
    /// Effect of a margin model change on one asset
    /// </summary>
    public record CoinbaseDerivativesMarginChange
    {
        /// <summary>
        /// ["<c>currency</c>"] Asset
        /// </summary>
        [JsonPropertyName("currency")]
        public string Asset { get; set; } = string.Empty;

        /// <summary>
        /// ["<c>new_state</c>"] New State
        /// </summary>
        [JsonPropertyName("new_state")]
        public CoinbaseDerivativesMarginState NewState { get; set; } = new();

        /// <summary>
        /// ["<c>old_state</c>"] Old State
        /// </summary>
        [JsonPropertyName("old_state")]
        public CoinbaseDerivativesMarginState OldState { get; set; } = new();
    }

    /// <summary>
    /// Margin and available balance for an asset
    /// </summary>
    public record CoinbaseDerivativesMarginState
    {
        /// <summary>
        /// ["<c>available_balance</c>"] Available Balance
        /// </summary>
        [JsonPropertyName("available_balance")]
        public decimal AvailableBalance { get; set; }

        /// <summary>
        /// ["<c>initial_margin_rate</c>"] Initial Margin Rate
        /// </summary>
        [JsonPropertyName("initial_margin_rate")]
        public decimal InitialMarginRate { get; set; }

        /// <summary>
        /// ["<c>maintenance_margin_rate</c>"] Maintenance Margin Rate
        /// </summary>
        [JsonPropertyName("maintenance_margin_rate")]
        public decimal MaintenanceMarginRate { get; set; }
    }
}
