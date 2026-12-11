using System.Text.Json.Serialization;
using CryptoExchange.Net.Attributes;
using CryptoExchange.Net.Converters.SystemTextJson;

namespace Coinbase.Net.Enums
{
    /// <summary>
    /// Global Derivatives combo status
    /// </summary>
    [JsonConverter(typeof(EnumConverter<CoinbaseDerivativesComboStatus>))]
    public enum CoinbaseDerivativesComboStatus
    {
        /// <summary>
        /// ["<c>active</c>"] Active
        /// </summary>
        [Map("active")]
        Active,
        /// <summary>
        /// ["<c>inactive</c>"] Inactive
        /// </summary>
        [Map("inactive")]
        Inactive
    }
}
