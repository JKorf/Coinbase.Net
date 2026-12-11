using System.Text.Json.Serialization;
using CryptoExchange.Net.Attributes;
using CryptoExchange.Net.Converters.SystemTextJson;

namespace Coinbase.Net.Enums
{
    /// <summary>
    /// Global Derivatives sort order
    /// </summary>
    [JsonConverter(typeof(EnumConverter<CoinbaseDerivativesSortOrder>))]
    public enum CoinbaseDerivativesSortOrder
    {
        /// <summary>
        /// ["<c>asc</c>"] Ascending
        /// </summary>
        [Map("asc")]
        Ascending,
        /// <summary>
        /// ["<c>desc</c>"] Descending
        /// </summary>
        [Map("desc")]
        Descending,
        /// <summary>
        /// ["<c>default</c>"] Default
        /// </summary>
        [Map("default")]
        Default
    }
}
