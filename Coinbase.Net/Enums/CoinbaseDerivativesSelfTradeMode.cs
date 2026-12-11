using System.Text.Json.Serialization;
using CryptoExchange.Net.Attributes;
using CryptoExchange.Net.Converters.SystemTextJson;

namespace Coinbase.Net.Enums
{
    /// <summary>
    /// Global Derivatives self trade mode
    /// </summary>
    [JsonConverter(typeof(EnumConverter<CoinbaseDerivativesSelfTradeMode>))]
    public enum CoinbaseDerivativesSelfTradeMode
    {
        /// <summary>
        /// ["<c>reject_taker</c>"] Reject Taker
        /// </summary>
        [Map("reject_taker")]
        RejectTaker,
        /// <summary>
        /// ["<c>cancel_maker</c>"] Cancel Maker
        /// </summary>
        [Map("cancel_maker")]
        CancelMaker
    }
}
