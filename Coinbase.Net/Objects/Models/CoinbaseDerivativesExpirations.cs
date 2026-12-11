using Coinbase.Net.Converters;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Coinbase.Net.Objects.Models
{
    /// <summary>
    /// Futures and option expiration labels
    /// </summary>
    [JsonConverter(typeof(CoinbaseDerivativesExpirationsConverter))]
    public record CoinbaseDerivativesExpirations
    {
        /// <summary>
        /// Expirations combined across all assets when the response is ungrouped
        /// </summary>
        public CoinbaseDerivativesExpirationDates? Combined { get; set; }

        /// <summary>
        /// Expirations keyed by settlement asset or index pair when the response is grouped
        /// </summary>
        public Dictionary<string, CoinbaseDerivativesExpirationDates> ByAssetOrPair { get; set; } = new Dictionary<string, CoinbaseDerivativesExpirationDates>();
    }

    /// <summary>
    /// Expiration labels by instrument kind
    /// </summary>
    public record CoinbaseDerivativesExpirationDates
    {
        /// <summary>
        /// ["<c>future</c>"] Futures expiration labels, including PERPETUAL when available
        /// </summary>
        [JsonPropertyName("future")]
        public string[]? Futures { get; set; }

        /// <summary>
        /// ["<c>option</c>"] Options expiration labels
        /// </summary>
        [JsonPropertyName("option")]
        public string[]? Options { get; set; }
    }
}
