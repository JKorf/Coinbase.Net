using System.Text.Json.Serialization;
using CryptoExchange.Net.Attributes;
using CryptoExchange.Net.Converters.SystemTextJson;

namespace Coinbase.Net.Enums
{
    /// <summary>
    /// Global Derivatives linked order type
    /// </summary>
    [JsonConverter(typeof(EnumConverter<CoinbaseDerivativesLinkedOrderType>))]
    public enum CoinbaseDerivativesLinkedOrderType
    {
        /// <summary>
        /// ["<c>one_triggers_other</c>"] One Triggers Other
        /// </summary>
        [Map("one_triggers_other")]
        OneTriggersOther,
        /// <summary>
        /// ["<c>one_cancels_other</c>"] One Cancels Other
        /// </summary>
        [Map("one_cancels_other")]
        OneCancelsOther,
        /// <summary>
        /// ["<c>one_triggers_one_cancels_other</c>"] One Triggers One Cancels Other
        /// </summary>
        [Map("one_triggers_one_cancels_other")]
        OneTriggersOneCancelsOther
    }
}
