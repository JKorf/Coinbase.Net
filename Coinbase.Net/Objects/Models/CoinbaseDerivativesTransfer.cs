using Coinbase.Net.Enums;
using System;
using System.Text.Json.Serialization;

namespace Coinbase.Net.Objects.Models
{
    /// <summary>
    /// Global Derivatives subaccount transfer
    /// </summary>
    public record CoinbaseDerivativesTransfer
    {
        /// <summary>
        /// ["<c>amount</c>"] Quantity
        /// </summary>
        [JsonPropertyName("amount")]
        public decimal Quantity { get; set; }

        /// <summary>
        /// ["<c>created_timestamp</c>"] Create Time
        /// </summary>
        [JsonPropertyName("created_timestamp")]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// ["<c>currency</c>"] Asset
        /// </summary>
        [JsonPropertyName("currency")]
        public string Asset { get; set; } = string.Empty;

        /// <summary>
        /// ["<c>direction</c>"] Direction
        /// </summary>
        [JsonPropertyName("direction")]
        public CoinbaseDerivativesTransferDirection? Direction { get; set; }

        /// <summary>
        /// ["<c>id</c>"] Id
        /// </summary>
        [JsonPropertyName("id")]
        public long Id { get; set; }

        /// <summary>
        /// ["<c>nonce</c>"] Nonce
        /// </summary>
        [JsonPropertyName("nonce")]
        public string? Nonce { get; set; }

        /// <summary>
        /// ["<c>other_side</c>"] Counterparty
        /// </summary>
        [JsonPropertyName("other_side")]
        public string Counterparty { get; set; } = string.Empty;

        /// <summary>
        /// ["<c>state</c>"] State
        /// </summary>
        [JsonPropertyName("state")]
        public string State { get; set; } = string.Empty;

        /// <summary>
        /// ["<c>type</c>"] Type
        /// </summary>
        [JsonPropertyName("type")]
        public CoinbaseDerivativesTransferType Type { get; set; }

        /// <summary>
        /// ["<c>updated_timestamp</c>"] Update Time
        /// </summary>
        [JsonPropertyName("updated_timestamp")]
        public DateTime UpdateTime { get; set; }
    }
}
