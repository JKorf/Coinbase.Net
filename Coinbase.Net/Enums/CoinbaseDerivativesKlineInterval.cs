using System.Text.Json.Serialization;
using CryptoExchange.Net.Attributes;
using CryptoExchange.Net.Converters.SystemTextJson;

namespace Coinbase.Net.Enums
{
    /// <summary>
    /// Global Derivatives kline interval
    /// </summary>
    [JsonConverter(typeof(EnumConverter<CoinbaseDerivativesKlineInterval>))]
    public enum CoinbaseDerivativesKlineInterval
    {
        /// <summary>
        /// ["<c>1</c>"] One Minute
        /// </summary>
        [Map("1")]
        OneMinute,
        /// <summary>
        /// ["<c>3</c>"] Three Minutes
        /// </summary>
        [Map("3")]
        ThreeMinutes,
        /// <summary>
        /// ["<c>5</c>"] Five Minutes
        /// </summary>
        [Map("5")]
        FiveMinutes,
        /// <summary>
        /// ["<c>10</c>"] Ten Minutes
        /// </summary>
        [Map("10")]
        TenMinutes,
        /// <summary>
        /// ["<c>15</c>"] Fifteen Minutes
        /// </summary>
        [Map("15")]
        FifteenMinutes,
        /// <summary>
        /// ["<c>30</c>"] Thirty Minutes
        /// </summary>
        [Map("30")]
        ThirtyMinutes,
        /// <summary>
        /// ["<c>60</c>"] One Hour
        /// </summary>
        [Map("60")]
        OneHour,
        /// <summary>
        /// ["<c>120</c>"] Two Hours
        /// </summary>
        [Map("120")]
        TwoHours,
        /// <summary>
        /// ["<c>180</c>"] Three Hours
        /// </summary>
        [Map("180")]
        ThreeHours,
        /// <summary>
        /// ["<c>360</c>"] Six Hours
        /// </summary>
        [Map("360")]
        SixHours,
        /// <summary>
        /// ["<c>720</c>"] Twelve Hours
        /// </summary>
        [Map("720")]
        TwelveHours,
        /// <summary>
        /// ["<c>1D</c>"] One Day
        /// </summary>
        [Map("1D")]
        OneDay
    }
}
