using System.Text.Json.Serialization;
using CryptoExchange.Net.Attributes;
using CryptoExchange.Net.Converters.SystemTextJson;

namespace Coinbase.Net.Enums
{
    /// <summary>
    /// Global Derivatives time in force
    /// </summary>
    [JsonConverter(typeof(EnumConverter<CoinbaseDerivativesTimeInForce>))]
    public enum CoinbaseDerivativesTimeInForce
    {
        /// <summary>
        /// ["<c>good_til_cancelled</c>"] Good Till Canceled
        /// </summary>
        [Map("good_til_cancelled")]
        GoodTillCanceled,
        /// <summary>
        /// ["<c>good_til_day</c>"] Good Til Day
        /// </summary>
        [Map("good_til_day")]
        GoodTilDay,
        /// <summary>
        /// ["<c>fill_or_kill</c>"] Fill Or Kill
        /// </summary>
        [Map("fill_or_kill")]
        FillOrKill,
        /// <summary>
        /// ["<c>immediate_or_cancel</c>"] Immediate Or Cancel
        /// </summary>
        [Map("immediate_or_cancel")]
        ImmediateOrCancel
    }
}
