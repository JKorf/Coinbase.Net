using System.Text.Json.Serialization;
using CryptoExchange.Net.Attributes;
using CryptoExchange.Net.Converters.SystemTextJson;

namespace Coinbase.Net.Enums
{
    /// <summary>
    /// Global Derivatives index type
    /// </summary>
    [JsonConverter(typeof(EnumConverter<CoinbaseDerivativesIndexType>))]
    public enum CoinbaseDerivativesIndexType
    {
        /// <summary>
        /// ["<c>all</c>"] All
        /// </summary>
        [Map("all")]
        All,
        /// <summary>
        /// ["<c>spot</c>"] Spot
        /// </summary>
        [Map("spot")]
        Spot,
        /// <summary>
        /// ["<c>derivative</c>"] Derivative
        /// </summary>
        [Map("derivative")]
        Derivative
    }
}
