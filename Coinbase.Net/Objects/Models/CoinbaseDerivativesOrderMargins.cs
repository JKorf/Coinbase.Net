using System.Text.Json.Serialization;

namespace Coinbase.Net.Objects.Models
{
    /// <summary>
    /// Global Derivatives order margins
    /// </summary>
    public record CoinbaseDerivativesOrderMargins
    {
        /// <summary>
        /// ["<c>buy</c>"] Buy
        /// </summary>
        [JsonPropertyName("buy")]
        public decimal? Buy { get; set; }

        /// <summary>
        /// ["<c>buy_maker_fee</c>"] Buy Maker Fee
        /// </summary>
        [JsonPropertyName("buy_maker_fee")]
        public decimal? BuyMakerFee { get; set; }

        /// <summary>
        /// ["<c>buy_taker_fee</c>"] Buy Taker Fee
        /// </summary>
        [JsonPropertyName("buy_taker_fee")]
        public decimal? BuyTakerFee { get; set; }

        /// <summary>
        /// ["<c>max_price</c>"] Max Price
        /// </summary>
        [JsonPropertyName("max_price")]
        public decimal? MaxPrice { get; set; }

        /// <summary>
        /// ["<c>min_price</c>"] Min Price
        /// </summary>
        [JsonPropertyName("min_price")]
        public decimal? MinPrice { get; set; }

        /// <summary>
        /// ["<c>sell</c>"] Sell
        /// </summary>
        [JsonPropertyName("sell")]
        public decimal? Sell { get; set; }

        /// <summary>
        /// ["<c>sell_maker_fee</c>"] Sell Maker Fee
        /// </summary>
        [JsonPropertyName("sell_maker_fee")]
        public decimal? SellMakerFee { get; set; }

        /// <summary>
        /// ["<c>sell_taker_fee</c>"] Sell Taker Fee
        /// </summary>
        [JsonPropertyName("sell_taker_fee")]
        public decimal? SellTakerFee { get; set; }
    }
}
