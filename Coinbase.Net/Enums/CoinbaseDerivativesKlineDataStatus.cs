using System.Text.Json.Serialization;
using CryptoExchange.Net.Attributes;
using CryptoExchange.Net.Converters.SystemTextJson;

namespace Coinbase.Net.Enums
{
    /// <summary>
    /// Global Derivatives kline data status
    /// </summary>
    [JsonConverter(typeof(EnumConverter<CoinbaseDerivativesKlineDataStatus>))]
    public enum CoinbaseDerivativesKlineDataStatus
    {
        /// <summary>
        /// ["<c>ok</c>"] Ok
        /// </summary>
        [Map("ok")]
        Ok,
        /// <summary>
        /// ["<c>no_data</c>"] No Data
        /// </summary>
        [Map("no_data")]
        NoData
    }
}
