using System.Text.Json.Serialization;

namespace Coinbase.Net.Objects.Models
{
    /// <summary>
    /// Global Derivatives trade quantities
    /// </summary>
    public record CoinbaseDerivativesTradeQuantities
    {
        /// <summary>
        /// ["<c>calls_volume</c>"] Calls Volume
        /// </summary>
        [JsonPropertyName("calls_volume")]
        public decimal? CallsVolume { get; set; }

        /// <summary>
        /// ["<c>calls_volume_30d</c>"] Calls Volume30d
        /// </summary>
        [JsonPropertyName("calls_volume_30d")]
        public decimal? CallsVolume30d { get; set; }

        /// <summary>
        /// ["<c>calls_volume_7d</c>"] Calls Volume7d
        /// </summary>
        [JsonPropertyName("calls_volume_7d")]
        public decimal? CallsVolume7d { get; set; }

        /// <summary>
        /// ["<c>currency</c>"] Asset
        /// </summary>
        [JsonPropertyName("currency")]
        public string Asset { get; set; } = string.Empty;

        /// <summary>
        /// ["<c>futures_volume</c>"] Futures Volume
        /// </summary>
        [JsonPropertyName("futures_volume")]
        public decimal? FuturesVolume { get; set; }

        /// <summary>
        /// ["<c>futures_volume_30d</c>"] Futures Volume30d
        /// </summary>
        [JsonPropertyName("futures_volume_30d")]
        public decimal? FuturesVolume30d { get; set; }

        /// <summary>
        /// ["<c>futures_volume_7d</c>"] Futures Volume7d
        /// </summary>
        [JsonPropertyName("futures_volume_7d")]
        public decimal? FuturesVolume7d { get; set; }

        /// <summary>
        /// ["<c>puts_volume</c>"] Puts Volume
        /// </summary>
        [JsonPropertyName("puts_volume")]
        public decimal? PutsVolume { get; set; }

        /// <summary>
        /// ["<c>puts_volume_30d</c>"] Puts Volume30d
        /// </summary>
        [JsonPropertyName("puts_volume_30d")]
        public decimal? PutsVolume30d { get; set; }

        /// <summary>
        /// ["<c>puts_volume_7d</c>"] Puts Volume7d
        /// </summary>
        [JsonPropertyName("puts_volume_7d")]
        public decimal? PutsVolume7d { get; set; }

        /// <summary>
        /// ["<c>spot_volume</c>"] Spot Volume
        /// </summary>
        [JsonPropertyName("spot_volume")]
        public decimal? SpotVolume { get; set; }

        /// <summary>
        /// ["<c>spot_volume_30d</c>"] Spot Volume30d
        /// </summary>
        [JsonPropertyName("spot_volume_30d")]
        public decimal? SpotVolume30d { get; set; }

        /// <summary>
        /// ["<c>spot_volume_7d</c>"] Spot Volume7d
        /// </summary>
        [JsonPropertyName("spot_volume_7d")]
        public decimal? SpotVolume7d { get; set; }
    }
}
