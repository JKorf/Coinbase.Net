using System.Text.Json.Serialization;
using CryptoExchange.Net.Attributes;
using CryptoExchange.Net.Converters.SystemTextJson;

namespace Coinbase.Net.Enums
{
    /// <summary>
    /// Global Derivatives close position order type
    /// </summary>
    [JsonConverter(typeof(EnumConverter<CoinbaseDerivativesClosePositionOrderType>))]
    public enum CoinbaseDerivativesClosePositionOrderType
    {
        /// <summary>
        /// ["<c>limit</c>"] Limit
        /// </summary>
        [Map("limit")]
        Limit,
        /// <summary>
        /// ["<c>market</c>"] Market
        /// </summary>
        [Map("market")]
        Market
    }
}
