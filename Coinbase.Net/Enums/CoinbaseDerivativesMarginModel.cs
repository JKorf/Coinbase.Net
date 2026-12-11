using System.Text.Json.Serialization;
using CryptoExchange.Net.Attributes;
using CryptoExchange.Net.Converters.SystemTextJson;

namespace Coinbase.Net.Enums
{
    /// <summary>
    /// Global Derivatives margin model
    /// </summary>
    [JsonConverter(typeof(EnumConverter<CoinbaseDerivativesMarginModel>))]
    public enum CoinbaseDerivativesMarginModel
    {
        /// <summary>
        /// ["<c>cross_pm</c>"] Cross Portfolio
        /// </summary>
        [Map("cross_pm")]
        CrossPortfolio,
        /// <summary>
        /// ["<c>cross_sm</c>"] Cross Standard
        /// </summary>
        [Map("cross_sm")]
        CrossStandard,
        /// <summary>
        /// ["<c>segregated_pm</c>"] Segregated Portfolio
        /// </summary>
        [Map("segregated_pm")]
        SegregatedPortfolio,
        /// <summary>
        /// ["<c>segregated_sm</c>"] Segregated Standard
        /// </summary>
        [Map("segregated_sm")]
        SegregatedStandard
    }
}
