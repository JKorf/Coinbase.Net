using System.Text.Json.Serialization;
using CryptoExchange.Net.Attributes;
using CryptoExchange.Net.Converters.SystemTextJson;

namespace Coinbase.Net.Enums
{
    /// <summary>
    /// Global Derivatives symbol option type
    /// </summary>
    [JsonConverter(typeof(EnumConverter<CoinbaseDerivativesSymbolOptionType>))]
    public enum CoinbaseDerivativesSymbolOptionType
    {
        /// <summary>
        /// ["<c>call</c>"] Call
        /// </summary>
        [Map("call")]
        Call,
        /// <summary>
        /// ["<c>put</c>"] Put
        /// </summary>
        [Map("put")]
        Put
    }
}
