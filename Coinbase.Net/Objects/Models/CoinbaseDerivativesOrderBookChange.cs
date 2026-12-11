using CryptoExchange.Net.Converters;
using CryptoExchange.Net.Converters.SystemTextJson;
using CryptoExchange.Net.Interfaces;
using Coinbase.Net.Enums;
using System.Text.Json.Serialization;

namespace Coinbase.Net.Objects.Models
{
    /// <summary>
    /// A change to an order book price level
    /// </summary>
    [JsonConverter(typeof(ArrayConverter<CoinbaseDerivativesOrderBookChange>))]
    public record CoinbaseDerivativesOrderBookChange : ISymbolOrderBookEntry
    {
        /// <summary>
        /// Order book action
        /// </summary>
        [ArrayProperty(0)]
        public CoinbaseDerivativesOrderBookAction Action { get; set; }

        /// <summary>
        /// Price level
        /// </summary>
        [ArrayProperty(1)]
        public decimal Price { get; set; }

        /// <summary>
        /// Quantity at the price level after the change
        /// </summary>
        [ArrayProperty(2)]
        public decimal Quantity { get; set; }
    }
}
