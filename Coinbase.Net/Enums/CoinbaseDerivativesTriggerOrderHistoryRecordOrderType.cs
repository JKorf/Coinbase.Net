using System.Text.Json.Serialization;
using CryptoExchange.Net.Attributes;
using CryptoExchange.Net.Converters.SystemTextJson;

namespace Coinbase.Net.Enums
{
    /// <summary>
    /// Global Derivatives trigger order history record order type
    /// </summary>
    [JsonConverter(typeof(EnumConverter<CoinbaseDerivativesTriggerOrderHistoryRecordOrderType>))]
    public enum CoinbaseDerivativesTriggerOrderHistoryRecordOrderType
    {
        /// <summary>
        /// ["<c>limit</c>"] Limit
        /// </summary>
        [Map("limit")]
        Limit,
        /// <summary>
        /// ["<c>market</c>"] Market
        /// </summary>
        [Map("market")]
        Market
    }
}
