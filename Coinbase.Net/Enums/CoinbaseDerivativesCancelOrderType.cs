using System.Text.Json.Serialization;
using CryptoExchange.Net.Attributes;
using CryptoExchange.Net.Converters.SystemTextJson;

namespace Coinbase.Net.Enums
{
    /// <summary>
    /// Global Derivatives cancel order type
    /// </summary>
    [JsonConverter(typeof(EnumConverter<CoinbaseDerivativesCancelOrderType>))]
    public enum CoinbaseDerivativesCancelOrderType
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
        /// ["<c>stop</c>"] Stop
        /// </summary>
        [Map("stop")]
        Stop,
        /// <summary>
        /// ["<c>take</c>"] Take
        /// </summary>
        [Map("take")]
        Take,
        /// <summary>
        /// ["<c>trailing_stop</c>"] Trailing Stop
        /// </summary>
        [Map("trailing_stop")]
        TrailingStop
    }
}
