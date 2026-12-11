using System.Text.Json.Serialization;
using CryptoExchange.Net.Attributes;
using CryptoExchange.Net.Converters.SystemTextJson;

namespace Coinbase.Net.Enums
{
    /// <summary>
    /// Global Derivatives index chart range
    /// </summary>
    [JsonConverter(typeof(EnumConverter<CoinbaseDerivativesIndexChartRange>))]
    public enum CoinbaseDerivativesIndexChartRange
    {
        /// <summary>
        /// ["<c>1h</c>"] One Hour
        /// </summary>
        [Map("1h")]
        OneHour,
        /// <summary>
        /// ["<c>1d</c>"] One Day
        /// </summary>
        [Map("1d")]
        OneDay,
        /// <summary>
        /// ["<c>2d</c>"] Two Days
        /// </summary>
        [Map("2d")]
        TwoDays,
        /// <summary>
        /// ["<c>1m</c>"] One Month
        /// </summary>
        [Map("1m")]
        OneMonth,
        /// <summary>
        /// ["<c>1y</c>"] One Year
        /// </summary>
        [Map("1y")]
        OneYear,
        /// <summary>
        /// ["<c>all</c>"] All
        /// </summary>
        [Map("all")]
        All
    }
}
