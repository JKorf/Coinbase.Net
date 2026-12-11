using CryptoExchange.Net.Converters;
using CryptoExchange.Net.Converters.SystemTextJson;
using CryptoExchange.Net.Interfaces;
using System.Text.Json.Serialization;

namespace Coinbase.Net.Objects.Models
{
    /// <summary>
    /// A level in an order book
    /// </summary>
    [JsonConverter(typeof(ArrayConverter<CoinbaseDerivativesOrderBookEntry>))]
    public record CoinbaseDerivativesOrderBookEntry : ISymbolOrderBookEntry
    {
        /// <summary>
        /// Price level
        /// </summary>
        [ArrayProperty(0)]
        public decimal Price { get; set; }

        /// <summary>
        /// Quantity at this price level
        /// </summary>
        [ArrayProperty(1)]
        public decimal Quantity { get; set; }
    }
}
