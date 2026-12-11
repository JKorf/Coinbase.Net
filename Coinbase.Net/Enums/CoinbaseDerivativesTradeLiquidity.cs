using System.Text.Json.Serialization;
using CryptoExchange.Net.Attributes;
using CryptoExchange.Net.Converters.SystemTextJson;

namespace Coinbase.Net.Enums
{
    /// <summary>
    /// Global Derivatives trade liquidity
    /// </summary>
    [JsonConverter(typeof(EnumConverter<CoinbaseDerivativesTradeLiquidity>))]
    public enum CoinbaseDerivativesTradeLiquidity
    {
        /// <summary>
        /// ["<c>M</c>"] M
        /// </summary>
        [Map("M")]
        M,
        /// <summary>
        /// ["<c>T</c>"] T
        /// </summary>
        [Map("T")]
        T
    }
}
