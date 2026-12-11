using System.Text.Json.Serialization;
using CryptoExchange.Net.Attributes;
using CryptoExchange.Net.Converters.SystemTextJson;

namespace Coinbase.Net.Enums
{
    /// <summary>
    /// Global Derivatives symbol underlying type
    /// </summary>
    [JsonConverter(typeof(EnumConverter<CoinbaseDerivativesSymbolUnderlyingType>))]
    public enum CoinbaseDerivativesSymbolUnderlyingType
    {
        /// <summary>
        /// ["<c>crypto</c>"] Crypto
        /// </summary>
        [Map("crypto")]
        Crypto,
        /// <summary>
        /// ["<c>equity</c>"] Equity
        /// </summary>
        [Map("equity")]
        Equity,
        /// <summary>
        /// ["<c>commodity</c>"] Commodity
        /// </summary>
        [Map("commodity")]
        Commodity,
        /// <summary>
        /// ["<c>preipo</c>"] Preipo
        /// </summary>
        [Map("preipo")]
        Preipo,
        /// <summary>
        /// ["<c>equity_etf</c>"] Equity Etf
        /// </summary>
        [Map("equity_etf")]
        EquityEtf,
        /// <summary>
        /// ["<c>crypto_index</c>"] Crypto Index
        /// </summary>
        [Map("crypto_index")]
        CryptoIndex,
        /// <summary>
        /// ["<c>adr</c>"] Adr
        /// </summary>
        [Map("adr")]
        Adr,
        /// <summary>
        /// ["<c>foreign_equity</c>"] Foreign Equity
        /// </summary>
        [Map("foreign_equity")]
        ForeignEquity,
        /// <summary>
        /// ["<c>equity_index</c>"] Equity Index
        /// </summary>
        [Map("equity_index")]
        EquityIndex,
        /// <summary>
        /// ["<c>commodity_index</c>"] Commodity Index
        /// </summary>
        [Map("commodity_index")]
        CommodityIndex,
        /// <summary>
        /// ["<c>commodity_etf</c>"] Commodity Etf
        /// </summary>
        [Map("commodity_etf")]
        CommodityEtf,
        /// <summary>
        /// ["<c>otc</c>"] Otc
        /// </summary>
        [Map("otc")]
        Otc
    }
}
