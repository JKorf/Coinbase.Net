using System.Text.Json.Serialization;

namespace Coinbase.Net.Objects.Models
{
    /// <summary>
    /// Global Derivatives contract size
    /// </summary>
    public record CoinbaseDerivativesContractSize
    {
        /// <summary>
        /// ["<c>contract_size</c>"] Contract Size
        /// </summary>
        [JsonPropertyName("contract_size")]
        public decimal? ContractSize { get; set; }
    }
}
