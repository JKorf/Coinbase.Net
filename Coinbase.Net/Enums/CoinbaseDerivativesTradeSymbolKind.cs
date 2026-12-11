using System.Text.Json.Serialization;
using CryptoExchange.Net.Attributes;
using CryptoExchange.Net.Converters.SystemTextJson;

namespace Coinbase.Net.Enums
{
    /// <summary>
    /// Global Derivatives trade symbol kind
    /// </summary>
    [JsonConverter(typeof(EnumConverter<CoinbaseDerivativesTradeSymbolKind>))]
    public enum CoinbaseDerivativesTradeSymbolKind
    {
        /// <summary>
        /// ["<c>future</c>"] Future
        /// </summary>
        [Map("future")]
        Future,
        /// <summary>
        /// ["<c>option</c>"] Option
        /// </summary>
        [Map("option")]
        Option,
        /// <summary>
        /// ["<c>spot</c>"] Spot
        /// </summary>
        [Map("spot")]
        Spot,
        /// <summary>
        /// ["<c>future_combo</c>"] Future Combo
        /// </summary>
        [Map("future_combo")]
        FutureCombo,
        /// <summary>
        /// ["<c>option_combo</c>"] Option Combo
        /// </summary>
        [Map("option_combo")]
        OptionCombo,
        /// <summary>
        /// ["<c>combo</c>"] Combo
        /// </summary>
        [Map("combo")]
        Combo,
        /// <summary>
        /// ["<c>any</c>"] Any
        /// </summary>
        [Map("any")]
        Any
    }
}
