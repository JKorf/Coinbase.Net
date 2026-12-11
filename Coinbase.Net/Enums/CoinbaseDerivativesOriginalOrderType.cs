using System.Text.Json.Serialization;
using CryptoExchange.Net.Attributes;
using CryptoExchange.Net.Converters.SystemTextJson;

namespace Coinbase.Net.Enums
{
    /// <summary>
    /// Global Derivatives original order type
    /// </summary>
    [JsonConverter(typeof(EnumConverter<CoinbaseDerivativesOriginalOrderType>))]
    public enum CoinbaseDerivativesOriginalOrderType
    {
        /// <summary>
        /// ["<c>market</c>"] Market
        /// </summary>
        [Map("market")]
        Market,
        /// <summary>
        /// ["<c>market_limit</c>"] Market Limit
        /// </summary>
        [Map("market_limit")]
        MarketLimit
    }
}
