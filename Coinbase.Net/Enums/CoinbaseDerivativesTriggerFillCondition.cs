using System.Text.Json.Serialization;
using CryptoExchange.Net.Attributes;
using CryptoExchange.Net.Converters.SystemTextJson;

namespace Coinbase.Net.Enums
{
    /// <summary>
    /// Global Derivatives trigger fill condition
    /// </summary>
    [JsonConverter(typeof(EnumConverter<CoinbaseDerivativesTriggerFillCondition>))]
    public enum CoinbaseDerivativesTriggerFillCondition
    {
        /// <summary>
        /// ["<c>first_hit</c>"] First Hit
        /// </summary>
        [Map("first_hit")]
        FirstHit,
        /// <summary>
        /// ["<c>complete_fill</c>"] Complete Fill
        /// </summary>
        [Map("complete_fill")]
        CompleteFill,
        /// <summary>
        /// ["<c>incremental</c>"] Incremental
        /// </summary>
        [Map("incremental")]
        Incremental
    }
}
