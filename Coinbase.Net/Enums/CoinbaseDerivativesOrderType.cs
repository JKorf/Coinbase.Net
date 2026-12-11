using System.Text.Json.Serialization;
using CryptoExchange.Net.Attributes;
using CryptoExchange.Net.Converters.SystemTextJson;

namespace Coinbase.Net.Enums
{
    /// <summary>
    /// Global Derivatives order type
    /// </summary>
    [JsonConverter(typeof(EnumConverter<CoinbaseDerivativesOrderType>))]
    public enum CoinbaseDerivativesOrderType
    {
        /// <summary>
        /// ["<c>limit</c>"] Limit
        /// </summary>
        [Map("limit")]
        Limit,
        /// <summary>
        /// ["<c>stop_limit</c>"] Stop Limit
        /// </summary>
        [Map("stop_limit")]
        StopLimit,
        /// <summary>
        /// ["<c>take_limit</c>"] Take Limit
        /// </summary>
        [Map("take_limit")]
        TakeLimit,
        /// <summary>
        /// ["<c>market</c>"] Market
        /// </summary>
        [Map("market")]
        Market,
        /// <summary>
        /// ["<c>stop_market</c>"] Stop Market
        /// </summary>
        [Map("stop_market")]
        StopMarket,
        /// <summary>
        /// ["<c>take_market</c>"] Take Market
        /// </summary>
        [Map("take_market")]
        TakeMarket,
        /// <summary>
        /// ["<c>market_limit</c>"] Market Limit
        /// </summary>
        [Map("market_limit")]
        MarketLimit,
        /// <summary>
        /// ["<c>trailing_stop</c>"] Trailing Stop
        /// </summary>
        [Map("trailing_stop")]
        TrailingStop
    }
}
