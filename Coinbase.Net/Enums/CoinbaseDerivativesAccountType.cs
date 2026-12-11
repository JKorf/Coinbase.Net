using System.Text.Json.Serialization;
using CryptoExchange.Net.Attributes;
using CryptoExchange.Net.Converters.SystemTextJson;

namespace Coinbase.Net.Enums
{
    /// <summary>
    /// Global Derivatives account type
    /// </summary>
    [JsonConverter(typeof(EnumConverter<CoinbaseDerivativesAccountType>))]
    public enum CoinbaseDerivativesAccountType
    {
        /// <summary>
        /// ["<c>main</c>"] Main
        /// </summary>
        [Map("main")]
        Main,
        /// <summary>
        /// ["<c>subaccount</c>"] Subaccount
        /// </summary>
        [Map("subaccount")]
        Subaccount
    }
}
