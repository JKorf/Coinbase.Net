using System.Text.Json.Serialization;
using CryptoExchange.Net.Attributes;
using CryptoExchange.Net.Converters.SystemTextJson;

namespace Coinbase.Net.Enums
{
    /// <summary>
    /// Global Derivatives user trade order type
    /// </summary>
    [JsonConverter(typeof(EnumConverter<CoinbaseDerivativesUserTradeOrderType>))]
    public enum CoinbaseDerivativesUserTradeOrderType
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
        Market,
        /// <summary>
        /// ["<c>liquidation</c>"] Liquidation
        /// </summary>
        [Map("liquidation")]
        Liquidation
    }
}
