using System.Text.Json.Serialization;
using CryptoExchange.Net.Attributes;
using CryptoExchange.Net.Converters.SystemTextJson;

namespace Coinbase.Net.Enums
{
    /// <summary>
    /// Global Derivatives trigger price type
    /// </summary>
    [JsonConverter(typeof(EnumConverter<CoinbaseDerivativesTriggerPriceType>))]
    public enum CoinbaseDerivativesTriggerPriceType
    {
        /// <summary>
        /// ["<c>index_price</c>"] Index Price
        /// </summary>
        [Map("index_price")]
        IndexPrice,
        /// <summary>
        /// ["<c>mark_price</c>"] Mark Price
        /// </summary>
        [Map("mark_price")]
        MarkPrice,
        /// <summary>
        /// ["<c>last_price</c>"] Last Price
        /// </summary>
        [Map("last_price")]
        LastPrice
    }
}
