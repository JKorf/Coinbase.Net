using System.Text.Json.Serialization;
using CryptoExchange.Net.Attributes;
using CryptoExchange.Net.Converters.SystemTextJson;

namespace Coinbase.Net.Enums
{
    /// <summary>
    /// Global Derivatives test result
    /// </summary>
    [JsonConverter(typeof(EnumConverter<CoinbaseDerivativesTestResult>))]
    public enum CoinbaseDerivativesTestResult
    {
        /// <summary>
        /// ["<c>exception</c>"] Exception
        /// </summary>
        [Map("exception")]
        Exception
    }
}
