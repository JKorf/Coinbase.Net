using Coinbase.Net.Enums;
using System;
using System.Text.Json.Serialization;

namespace Coinbase.Net.Objects.Models
{
    /// <summary>
    /// Global Derivatives combo
    /// </summary>
    public record CoinbaseDerivativesCombo
    {
        /// <summary>
        /// ["<c>creation_timestamp</c>"] Create Time
        /// </summary>
        [JsonPropertyName("creation_timestamp")]
        public DateTime? CreateTime { get; set; }

        /// <summary>
        /// ["<c>id</c>"] Id
        /// </summary>
        [JsonPropertyName("id")]
        public string? Id { get; set; }

        /// <summary>
        /// ["<c>instrument_id</c>"] Symbol Id
        /// </summary>
        [JsonPropertyName("instrument_id")]
        public long? SymbolId { get; set; }

        /// <summary>
        /// ["<c>legs</c>"] Legs
        /// </summary>
        [JsonPropertyName("legs")]
        public CoinbaseDerivativesComboLeg[]? Legs { get; set; }

        /// <summary>
        /// ["<c>state</c>"] State
        /// </summary>
        [JsonPropertyName("state")]
        public CoinbaseDerivativesComboStatus? State { get; set; }

        /// <summary>
        /// ["<c>state_timestamp</c>"] State Time
        /// </summary>
        [JsonPropertyName("state_timestamp")]
        public DateTime? StateTime { get; set; }
    }
}
