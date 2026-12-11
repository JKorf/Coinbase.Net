using System.Text.Json.Serialization;

namespace Coinbase.Net.Objects.Models
{
    /// <summary>
    /// Global Derivatives order quantity limits
    /// </summary>
    public record CoinbaseDerivativesOrderQuantityLimits
    {
        /// <summary>
        /// ["<c>buy_notional</c>"] Buy Notional
        /// </summary>
        [JsonPropertyName("buy_notional")]
        public decimal? BuyNotional { get; set; }

        /// <summary>
        /// ["<c>sell_notional</c>"] Sell Notional
        /// </summary>
        [JsonPropertyName("sell_notional")]
        public decimal? SellNotional { get; set; }
    }
}
