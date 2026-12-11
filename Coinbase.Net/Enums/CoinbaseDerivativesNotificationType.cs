using CryptoExchange.Net.Attributes;
using CryptoExchange.Net.Converters.SystemTextJson;
using System.Text.Json.Serialization;

namespace Coinbase.Net.Enums
{
    /// <summary>
    /// Type of a market data notification
    /// </summary>
    [JsonConverter(typeof(EnumConverter<CoinbaseDerivativesNotificationType>))]
    public enum CoinbaseDerivativesNotificationType
    {
        /// <summary>
        /// ["<c>snapshot</c>"] Snapshot
        /// </summary>
        [Map("snapshot")]
        Snapshot,

        /// <summary>
        /// ["<c>change</c>"] Change
        /// </summary>
        [Map("change")]
        Change,
    }
}
