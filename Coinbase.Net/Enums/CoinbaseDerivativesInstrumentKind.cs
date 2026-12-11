using System.Text.Json.Serialization;
using CryptoExchange.Net.Attributes;
using CryptoExchange.Net.Converters.SystemTextJson;

namespace Coinbase.Net.Enums
{
    /// <summary>
    /// Global Derivatives instrument kind
    /// </summary>
    [JsonConverter(typeof(EnumConverter<CoinbaseDerivativesInstrumentKind>))]
    public enum CoinbaseDerivativesInstrumentKind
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
        /// ["<c>future_combo</c>"] Future Combo
        /// </summary>
        [Map("future_combo")]
        FutureCombo,
        /// <summary>
        /// ["<c>option_combo</c>"] Option Combo
        /// </summary>
        [Map("option_combo")]
        OptionCombo
    }
}
