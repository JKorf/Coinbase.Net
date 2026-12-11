using System.Text.Json.Serialization;
using CryptoExchange.Net.Attributes;
using CryptoExchange.Net.Converters.SystemTextJson;

namespace Coinbase.Net.Enums
{
    /// <summary>
    /// Global Derivatives open order type
    /// </summary>
    [JsonConverter(typeof(EnumConverter<CoinbaseDerivativesOpenOrderType>))]
    public enum CoinbaseDerivativesOpenOrderType
    {
        /// <summary>
        /// ["<c>all</c>"] All
        /// </summary>
        [Map("all")]
        All,
        /// <summary>
        /// ["<c>limit</c>"] Limit
        /// </summary>
        [Map("limit")]
        Limit,
        /// <summary>
        /// ["<c>trigger_all</c>"] Trigger All
        /// </summary>
        [Map("trigger_all")]
        TriggerAll,
        /// <summary>
        /// ["<c>stop_all</c>"] Stop All
        /// </summary>
        [Map("stop_all")]
        StopAll,
        /// <summary>
        /// ["<c>stop_limit</c>"] Stop Limit
        /// </summary>
        [Map("stop_limit")]
        StopLimit,
        /// <summary>
        /// ["<c>stop_market</c>"] Stop Market
        /// </summary>
        [Map("stop_market")]
        StopMarket,
        /// <summary>
        /// ["<c>take_all</c>"] Take All
        /// </summary>
        [Map("take_all")]
        TakeAll,
        /// <summary>
        /// ["<c>take_limit</c>"] Take Limit
        /// </summary>
        [Map("take_limit")]
        TakeLimit,
        /// <summary>
        /// ["<c>take_market</c>"] Take Market
        /// </summary>
        [Map("take_market")]
        TakeMarket,
        /// <summary>
        /// ["<c>trailing_all</c>"] Trailing All
        /// </summary>
        [Map("trailing_all")]
        TrailingAll,
        /// <summary>
        /// ["<c>trailing_stop</c>"] Trailing Stop
        /// </summary>
        [Map("trailing_stop")]
        TrailingStop
    }
}
