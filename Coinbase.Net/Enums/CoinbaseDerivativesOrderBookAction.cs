using CryptoExchange.Net.Attributes;
using CryptoExchange.Net.Converters.SystemTextJson;
using System.Text.Json.Serialization;

namespace Coinbase.Net.Enums
{
    /// <summary>
    /// Action to apply to an order book level
    /// </summary>
    [JsonConverter(typeof(EnumConverter<CoinbaseDerivativesOrderBookAction>))]
    public enum CoinbaseDerivativesOrderBookAction
    {
        /// <summary>
        /// ["<c>new</c>"] New
        /// </summary>
        [Map("new")]
        New,

        /// <summary>
        /// ["<c>change</c>"] Change
        /// </summary>
        [Map("change")]
        Change,

        /// <summary>
        /// ["<c>delete</c>"] Delete
        /// </summary>
        [Map("delete")]
        Delete,
    }
}
