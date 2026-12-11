using System.Text.Json.Serialization;

namespace Coinbase.Net.Objects.Models
{
    /// <summary>
    /// Global Derivatives funding chart
    /// </summary>
    public record CoinbaseDerivativesFundingChart
    {
        /// <summary>
        /// ["<c>current_interest</c>"] Current Interest
        /// </summary>
        [JsonPropertyName("current_interest")]
        public decimal? CurrentInterest { get; set; }

        /// <summary>
        /// ["<c>data</c>"] Data
        /// </summary>
        [JsonPropertyName("data")]
        public CoinbaseDerivativesFundingChartPoint[] Data { get; set; } = [];

        /// <summary>
        /// ["<c>interest_8h</c>"] Interest8h
        /// </summary>
        [JsonPropertyName("interest_8h")]
        public decimal? Interest8h { get; set; }
    }
}
