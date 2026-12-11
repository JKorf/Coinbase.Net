using System.Text.Json.Serialization;

namespace Coinbase.Net.Objects.Models
{
    /// <summary>
    /// Global Derivatives index price details
    /// </summary>
    public record CoinbaseDerivativesIndexPriceDetails
    {
        /// <summary>
        /// ["<c>future_combo_creation_enabled</c>"] Future Combo Creation Enabled
        /// </summary>
        [JsonPropertyName("future_combo_creation_enabled")]
        public bool? FutureComboCreationEnabled { get; set; }

        /// <summary>
        /// ["<c>name</c>"] Name
        /// </summary>
        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// ["<c>option_combo_creation_enabled</c>"] Option Combo Creation Enabled
        /// </summary>
        [JsonPropertyName("option_combo_creation_enabled")]
        public bool? OptionComboCreationEnabled { get; set; }
    }
}
