using System.Text.Json.Serialization;

namespace Coinbase.Net.Objects.Models
{
    /// <summary>
    /// Global Derivatives max order quantity
    /// </summary>
    public record CoinbaseDerivativesMaxOrderQuantity
    {
        /// <summary>
        /// ["<c>buy_price</c>"] Buy Price
        /// </summary>
        [JsonPropertyName("buy_price")]
        public decimal? BuyPrice { get; set; }

        /// <summary>
        /// ["<c>max_tradable_amount</c>"] Max Tradable Quantity
        /// </summary>
        [JsonPropertyName("max_tradable_amount")]
        public CoinbaseDerivativesOrderQuantityLimits? MaxTradableQuantity { get; set; }

        /// <summary>
        /// ["<c>max_tradable_amount_reduce_only</c>"] Max Reduce Only Quantity
        /// </summary>
        [JsonPropertyName("max_tradable_amount_reduce_only")]
        public CoinbaseDerivativesOrderQuantityLimits? MaxReduceOnlyQuantity { get; set; }

        /// <summary>
        /// ["<c>sell_price</c>"] Sell Price
        /// </summary>
        [JsonPropertyName("sell_price")]
        public decimal? SellPrice { get; set; }
    }
}
