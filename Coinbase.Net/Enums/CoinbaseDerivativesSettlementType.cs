using System.Text.Json.Serialization;
using CryptoExchange.Net.Attributes;
using CryptoExchange.Net.Converters.SystemTextJson;

namespace Coinbase.Net.Enums
{
    /// <summary>
    /// Global Derivatives settlement type
    /// </summary>
    [JsonConverter(typeof(EnumConverter<CoinbaseDerivativesSettlementType>))]
    public enum CoinbaseDerivativesSettlementType
    {
        /// <summary>
        /// ["<c>settlement</c>"] Settlement
        /// </summary>
        [Map("settlement")]
        Settlement,
        /// <summary>
        /// ["<c>delivery</c>"] Delivery
        /// </summary>
        [Map("delivery")]
        Delivery,
        /// <summary>
        /// ["<c>bankruptcy</c>"] Bankruptcy
        /// </summary>
        [Map("bankruptcy")]
        Bankruptcy
    }
}
