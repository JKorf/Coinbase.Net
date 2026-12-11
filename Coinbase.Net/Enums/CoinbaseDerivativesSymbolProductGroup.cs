using System.Text.Json.Serialization;
using CryptoExchange.Net.Attributes;
using CryptoExchange.Net.Converters.SystemTextJson;

namespace Coinbase.Net.Enums
{
    /// <summary>
    /// Global Derivatives symbol product group
    /// </summary>
    [JsonConverter(typeof(EnumConverter<CoinbaseDerivativesSymbolProductGroup>))]
    public enum CoinbaseDerivativesSymbolProductGroup
    {
        /// <summary>
        /// ["<c>BTC</c>"] BTC
        /// </summary>
        [Map("BTC")]
        BTC,
        /// <summary>
        /// ["<c>ETH</c>"] ETH
        /// </summary>
        [Map("ETH")]
        ETH,
        /// <summary>
        /// ["<c>TIER_2</c>"] TIER2
        /// </summary>
        [Map("TIER_2")]
        TIER2,
        /// <summary>
        /// ["<c>TIER_3</c>"] TIER3
        /// </summary>
        [Map("TIER_3")]
        TIER3
    }
}
