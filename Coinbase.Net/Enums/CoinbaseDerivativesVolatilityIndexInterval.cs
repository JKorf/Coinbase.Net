using System.Text.Json.Serialization;
using CryptoExchange.Net.Attributes;
using CryptoExchange.Net.Converters.SystemTextJson;

namespace Coinbase.Net.Enums
{
    /// <summary>
    /// Global Derivatives volatility index interval
    /// </summary>
    [JsonConverter(typeof(EnumConverter<CoinbaseDerivativesVolatilityIndexInterval>))]
    public enum CoinbaseDerivativesVolatilityIndexInterval
    {
        /// <summary>
        /// ["<c>1</c>"] One Second
        /// </summary>
        [Map("1")]
        OneSecond,
        /// <summary>
        /// ["<c>60</c>"] One Minute
        /// </summary>
        [Map("60")]
        OneMinute,
        /// <summary>
        /// ["<c>3600</c>"] One Hour
        /// </summary>
        [Map("3600")]
        OneHour,
        /// <summary>
        /// ["<c>43200</c>"] Twelve Hours
        /// </summary>
        [Map("43200")]
        TwelveHours,
        /// <summary>
        /// ["<c>1D</c>"] One Day
        /// </summary>
        [Map("1D")]
        OneDay
    }
}
