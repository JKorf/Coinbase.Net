using System.Text.Json.Serialization;
using CryptoExchange.Net.Attributes;
using CryptoExchange.Net.Converters.SystemTextJson;

namespace Coinbase.Net.Enums
{
    /// <summary>
    /// Global Derivatives ticker state
    /// </summary>
    [JsonConverter(typeof(EnumConverter<CoinbaseDerivativesTickerState>))]
    public enum CoinbaseDerivativesTickerState
    {
        /// <summary>
        /// ["<c>open</c>"] Open
        /// </summary>
        [Map("open")]
        Open,
        /// <summary>
        /// ["<c>settlement</c>"] Settlement
        /// </summary>
        [Map("settlement")]
        Settlement,
        /// <summary>
        /// ["<c>delivered</c>"] Delivered
        /// </summary>
        [Map("delivered")]
        Delivered,
        /// <summary>
        /// ["<c>inactive</c>"] Inactive
        /// </summary>
        [Map("inactive")]
        Inactive,
        /// <summary>
        /// ["<c>locked</c>"] Locked
        /// </summary>
        [Map("locked")]
        Locked,
        /// <summary>
        /// ["<c>halted</c>"] Halted
        /// </summary>
        [Map("halted")]
        Halted,
        /// <summary>
        /// ["<c>archivized</c>"] Archivized
        /// </summary>
        [Map("archivized")]
        Archivized
    }
}
