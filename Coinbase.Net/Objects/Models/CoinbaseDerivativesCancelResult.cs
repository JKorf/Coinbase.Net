using Coinbase.Net.Converters;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Coinbase.Net.Objects.Models
{
    /// <summary>
    /// Result of a bulk order or quote cancellation
    /// </summary>
    [JsonConverter(typeof(CoinbaseDerivativesCancelResultConverter))]
    public record CoinbaseDerivativesCancelResult
    {


        /// <summary>
        /// Number canceled when requesting a count
        /// </summary>
        public int? CanceledCount { get; set; }

        /// <summary>
        /// Execution reports when requesting detailed results
        /// </summary>
        public CoinbaseDerivativesCancellationReport[]? Reports { get; set; }
    }

    /// <summary>
    /// Execution report from a detailed cancellation
    /// </summary>
    public record CoinbaseDerivativesCancellationReport
    {
        /// <summary>
        /// ["<c>order</c>"] Canceled order
        /// </summary>
        [JsonPropertyName("order")]
        public CoinbaseDerivativesOrder? Order { get; set; }

        /// <summary>
        /// ["<c>error</c>"] Error for this cancellation
        /// </summary>
        [JsonPropertyName("error")]
        public CoinbaseDerivativesCancellationError? Error { get; set; }
    }

    /// <summary>
    /// Error for an individual cancellation
    /// </summary>
    public record CoinbaseDerivativesCancellationError
    {
        /// <summary>
        /// ["<c>code</c>"] Gateway error code
        /// </summary>
        [JsonPropertyName("code")]
        public int Code { get; set; }

        /// <summary>
        /// ["<c>message</c>"] Error message
        /// </summary>
        [JsonPropertyName("message")]
        public string? Message { get; set; }

        /// <summary>
        /// ["<c>data</c>"] Additional gateway error details
        /// </summary>
        [JsonPropertyName("data")]
        public JsonElement? Data { get; set; }
    }
}
