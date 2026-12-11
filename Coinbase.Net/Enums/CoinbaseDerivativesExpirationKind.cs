using System.Text.Json.Serialization;
using CryptoExchange.Net.Attributes;
using CryptoExchange.Net.Converters.SystemTextJson;

namespace Coinbase.Net.Enums
{
    /// <summary>
    /// Global Derivatives expiration kind
    /// </summary>
    [JsonConverter(typeof(EnumConverter<CoinbaseDerivativesExpirationKind>))]
    public enum CoinbaseDerivativesExpirationKind
    {
        /// <summary>
        /// ["<c>future</c>"] Future
        /// </summary>
        [Map("future")]
        Future,
        /// <summary>
        /// ["<c>option</c>"] Option
        /// </summary>
        [Map("option")]
        Option,
        /// <summary>
        /// ["<c>any</c>"] Any
        /// </summary>
        [Map("any")]
        Any
    }
}
