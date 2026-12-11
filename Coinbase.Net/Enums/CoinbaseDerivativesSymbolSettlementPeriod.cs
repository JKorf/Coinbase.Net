using System.Text.Json.Serialization;
using CryptoExchange.Net.Attributes;
using CryptoExchange.Net.Converters.SystemTextJson;

namespace Coinbase.Net.Enums
{
    /// <summary>
    /// Global Derivatives symbol settlement period
    /// </summary>
    [JsonConverter(typeof(EnumConverter<CoinbaseDerivativesSymbolSettlementPeriod>))]
    public enum CoinbaseDerivativesSymbolSettlementPeriod
    {
        /// <summary>
        /// ["<c>month</c>"] Month
        /// </summary>
        [Map("month")]
        Month,
        /// <summary>
        /// ["<c>week</c>"] Week
        /// </summary>
        [Map("week")]
        Week,
        /// <summary>
        /// ["<c>perpetual</c>"] Perpetual
        /// </summary>
        [Map("perpetual")]
        Perpetual
    }
}
