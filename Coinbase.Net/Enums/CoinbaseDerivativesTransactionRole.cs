using System.Text.Json.Serialization;
using CryptoExchange.Net.Attributes;
using CryptoExchange.Net.Converters.SystemTextJson;

namespace Coinbase.Net.Enums
{
    /// <summary>
    /// Role in a derivatives account transfer
    /// </summary>
    [JsonConverter(typeof(EnumConverter<CoinbaseDerivativesTransactionRole>))]
    public enum CoinbaseDerivativesTransactionRole
    {
        /// <summary>
        /// ["<c>source</c>"] The source of the transfer
        /// </summary>
        [Map("source")]
        Source,
        /// <summary>
        /// ["<c>destination</c>"] The destination of the transfer
        /// </summary>
        [Map("destination")]
        Destination
    }
}
