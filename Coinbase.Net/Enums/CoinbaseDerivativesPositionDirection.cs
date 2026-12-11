using System.Text.Json.Serialization;
using CryptoExchange.Net.Attributes;
using CryptoExchange.Net.Converters.SystemTextJson;

namespace Coinbase.Net.Enums
{
    /// <summary>
    /// Global Derivatives position direction
    /// </summary>
    [JsonConverter(typeof(EnumConverter<CoinbaseDerivativesPositionDirection>))]
    public enum CoinbaseDerivativesPositionDirection
    {
        /// <summary>
        /// ["<c>zero</c>"] None
        /// </summary>
        [Map("zero")]
        None,
        /// <summary>
        /// ["<c>buy</c>"] Long
        /// </summary>
        [Map("buy")]
        Long,
        /// <summary>
        /// ["<c>sell</c>"] Short
        /// </summary>
        [Map("sell")]
        Short
    }
}
