using CryptoExchange.Net.Attributes;
using CryptoExchange.Net.Converters.SystemTextJson;
using System.Text.Json.Serialization;

namespace Coinbase.Net.Enums
{
    /// <summary>
    /// WebSocket update aggregation interval
    /// </summary>
    [JsonConverter(typeof(EnumConverter<CoinbaseDerivativesTickerUpdateInterval>))]
    public enum CoinbaseDerivativesTickerUpdateInterval
    {
        /// <summary>
        /// ["<c>100ms</c>"] Aggregated every 100 milliseconds
        /// </summary>
        [Map("100ms")]
        HundredMilliseconds,

        /// <summary>
        /// ["<c>agg2</c>"] Aggregated every two seconds
        /// </summary>
        [Map("agg2")]
        TwoSeconds,

        /// <summary>
        /// ["<c>raw</c>"] Raw updates, available on authenticated connections
        /// </summary>
        [Map("raw")]
        Raw,
    }
}
