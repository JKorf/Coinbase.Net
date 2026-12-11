using System.Text.Json.Serialization;
using CryptoExchange.Net.Attributes;
using CryptoExchange.Net.Converters.SystemTextJson;

namespace Coinbase.Net.Enums
{
    /// <summary>
    /// Global Derivatives assets coin type
    /// </summary>
    [JsonConverter(typeof(EnumConverter<CoinbaseDerivativesAssetsCoinType>))]
    public enum CoinbaseDerivativesAssetsCoinType
    {
        /// <summary>
        /// ["<c>BITCOIN</c>"] BITCOIN
        /// </summary>
        [Map("BITCOIN")]
        BITCOIN,
        /// <summary>
        /// ["<c>ETHER</c>"] ETHER
        /// </summary>
        [Map("ETHER")]
        ETHER
    }
}
