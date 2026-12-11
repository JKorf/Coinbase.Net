using System.Text.Json.Serialization;
using CryptoExchange.Net.Attributes;
using CryptoExchange.Net.Converters.SystemTextJson;

namespace Coinbase.Net.Enums
{
    /// <summary>
    /// Global Derivatives order status
    /// </summary>
    [JsonConverter(typeof(EnumConverter<CoinbaseDerivativesOrderStatus>))]
    public enum CoinbaseDerivativesOrderStatus
    {
        /// <summary>
        /// ["<c>open</c>"] Open
        /// </summary>
        [Map("open")]
        Open,
        /// <summary>
        /// ["<c>filled</c>"] Filled
        /// </summary>
        [Map("filled")]
        Filled,
        /// <summary>
        /// ["<c>rejected</c>"] Rejected
        /// </summary>
        [Map("rejected")]
        Rejected,
        /// <summary>
        /// ["<c>cancelled</c>"] Cancelled
        /// </summary>
        [Map("cancelled")]
        Cancelled,
        /// <summary>
        /// ["<c>untriggered</c>"] Untriggered
        /// </summary>
        [Map("untriggered")]
        Untriggered,
        /// <summary>
        /// ["<c>triggered</c>"] Triggered
        /// </summary>
        [Map("triggered")]
        Triggered
    }
}
