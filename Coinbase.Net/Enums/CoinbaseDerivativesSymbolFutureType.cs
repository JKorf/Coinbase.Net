using System.Text.Json.Serialization;
using CryptoExchange.Net.Attributes;
using CryptoExchange.Net.Converters.SystemTextJson;

namespace Coinbase.Net.Enums
{
    /// <summary>
    /// Global Derivatives symbol future type
    /// </summary>
    [JsonConverter(typeof(EnumConverter<CoinbaseDerivativesSymbolFutureType>))]
    public enum CoinbaseDerivativesSymbolFutureType
    {
        /// <summary>
        /// ["<c>linear</c>"] Linear
        /// </summary>
        [Map("linear")]
        Linear,
        /// <summary>
        /// ["<c>reversed</c>"] Reversed
        /// </summary>
        [Map("reversed")]
        Reversed
    }
}
