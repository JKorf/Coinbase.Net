using System.Text.Json.Serialization;
using CryptoExchange.Net.Attributes;
using CryptoExchange.Net.Converters.SystemTextJson;

namespace Coinbase.Net.Enums
{
    /// <summary>
    /// Global Derivatives fee type
    /// </summary>
    [JsonConverter(typeof(EnumConverter<CoinbaseDerivativesFeeType>))]
    public enum CoinbaseDerivativesFeeType
    {
        /// <summary>
        /// ["<c>relative</c>"] Relative
        /// </summary>
        [Map("relative")]
        Relative,
        /// <summary>
        /// ["<c>fixed</c>"] Fixed
        /// </summary>
        [Map("fixed")]
        Fixed
    }
}
