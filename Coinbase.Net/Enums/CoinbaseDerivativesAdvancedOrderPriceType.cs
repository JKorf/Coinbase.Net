using System.Text.Json.Serialization;
using CryptoExchange.Net.Attributes;
using CryptoExchange.Net.Converters.SystemTextJson;

namespace Coinbase.Net.Enums
{
    /// <summary>
    /// Global Derivatives advanced order price type
    /// </summary>
    [JsonConverter(typeof(EnumConverter<CoinbaseDerivativesAdvancedOrderPriceType>))]
    public enum CoinbaseDerivativesAdvancedOrderPriceType
    {
        /// <summary>
        /// ["<c>usd</c>"] Usd
        /// </summary>
        [Map("usd")]
        Usd,
        /// <summary>
        /// ["<c>implv</c>"] Implied Volatility
        /// </summary>
        [Map("implv")]
        ImpliedVolatility
    }
}
