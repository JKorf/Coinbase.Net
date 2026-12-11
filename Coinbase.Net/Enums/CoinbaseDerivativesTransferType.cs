using System.Text.Json.Serialization;
using CryptoExchange.Net.Attributes;
using CryptoExchange.Net.Converters.SystemTextJson;

namespace Coinbase.Net.Enums
{
    /// <summary>
    /// Global Derivatives transfer type
    /// </summary>
    [JsonConverter(typeof(EnumConverter<CoinbaseDerivativesTransferType>))]
    public enum CoinbaseDerivativesTransferType
    {
        /// <summary>
        /// ["<c>user</c>"] User
        /// </summary>
        [Map("user")]
        User,
        /// <summary>
        /// ["<c>subaccount</c>"] Subaccount
        /// </summary>
        [Map("subaccount")]
        Subaccount
    }
}
