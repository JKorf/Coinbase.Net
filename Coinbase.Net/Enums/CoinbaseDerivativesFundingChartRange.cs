using System.Text.Json.Serialization;
using CryptoExchange.Net.Attributes;
using CryptoExchange.Net.Converters.SystemTextJson;

namespace Coinbase.Net.Enums
{
    /// <summary>
    /// Global Derivatives funding chart range
    /// </summary>
    [JsonConverter(typeof(EnumConverter<CoinbaseDerivativesFundingChartRange>))]
    public enum CoinbaseDerivativesFundingChartRange
    {
        /// <summary>
        /// ["<c>8h</c>"] Eight Hours
        /// </summary>
        [Map("8h")]
        EightHours,
        /// <summary>
        /// ["<c>24h</c>"] Twenty Four Hours
        /// </summary>
        [Map("24h")]
        TwentyFourHours,
        /// <summary>
        /// ["<c>1m</c>"] One Month
        /// </summary>
        [Map("1m")]
        OneMonth
    }
}
