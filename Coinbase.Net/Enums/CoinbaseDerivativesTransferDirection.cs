using System.Text.Json.Serialization;
using CryptoExchange.Net.Attributes;
using CryptoExchange.Net.Converters.SystemTextJson;

namespace Coinbase.Net.Enums
{
    /// <summary>
    /// Global Derivatives transfer direction
    /// </summary>
    [JsonConverter(typeof(EnumConverter<CoinbaseDerivativesTransferDirection>))]
    public enum CoinbaseDerivativesTransferDirection
    {
        /// <summary>
        /// ["<c>payment</c>"] Payment
        /// </summary>
        [Map("payment")]
        Payment,
        /// <summary>
        /// ["<c>income</c>"] Income
        /// </summary>
        [Map("income")]
        Income
    }
}
