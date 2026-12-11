using System;
using System.Text.Json.Serialization;

namespace Coinbase.Net.Objects.Models
{
    /// <summary>
    /// Global Derivatives announcement
    /// </summary>
    public record CoinbaseDerivativesAnnouncement
    {
        /// <summary>
        /// ["<c>body</c>"] Body
        /// </summary>
        [JsonPropertyName("body")]
        public string Body { get; set; } = string.Empty;

        /// <summary>
        /// ["<c>confirmation</c>"] Confirmation
        /// </summary>
        [JsonPropertyName("confirmation")]
        public bool? Confirmation { get; set; }

        /// <summary>
        /// ["<c>id</c>"] Id
        /// </summary>
        [JsonPropertyName("id")]
        public decimal? Id { get; set; }

        /// <summary>
        /// ["<c>important</c>"] Important
        /// </summary>
        [JsonPropertyName("important")]
        public bool? Important { get; set; }

        /// <summary>
        /// ["<c>publication_timestamp</c>"] Publication Time
        /// </summary>
        [JsonPropertyName("publication_timestamp")]
        public DateTime? PublicationTime { get; set; }

        /// <summary>
        /// ["<c>title</c>"] Title
        /// </summary>
        [JsonPropertyName("title")]
        public string Title { get; set; } = string.Empty;
    }
}
