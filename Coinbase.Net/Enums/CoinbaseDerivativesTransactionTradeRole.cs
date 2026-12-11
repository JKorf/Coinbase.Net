using System.Text.Json.Serialization;
using CryptoExchange.Net.Attributes;
using CryptoExchange.Net.Converters.SystemTextJson;

namespace Coinbase.Net.Enums
{
    /// <summary>
    /// Trade or fee role in a derivatives transaction
    /// </summary>
    [JsonConverter(typeof(EnumConverter<CoinbaseDerivativesTransactionTradeRole>))]
    public enum CoinbaseDerivativesTransactionTradeRole
    {
        /// <summary>
        /// ["<c>maker</c>"] Maker
        /// </summary>
        [Map("maker")]
        Maker,
        /// <summary>
        /// ["<c>taker</c>"] Taker
        /// </summary>
        [Map("taker")]
        Taker
    }
}
