using System.Text.Json.Serialization;
using CryptoExchange.Net.Attributes;
using CryptoExchange.Net.Converters.SystemTextJson;

namespace Coinbase.Net.Enums
{
    /// <summary>
    /// Global Derivatives liquidation side
    /// </summary>
    [JsonConverter(typeof(EnumConverter<CoinbaseDerivativesLiquidationSide>))]
    public enum CoinbaseDerivativesLiquidationSide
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
        T,
        /// <summary>
        /// ["<c>MT</c>"] MT
        /// </summary>
        [Map("MT")]
        MT
    }
}
