using Coinbase.Net.Converters;
using Coinbase.Net.Objects.Models;
using System.Text.Json.Serialization;

namespace Coinbase.Net.Objects.Internal
{
    internal abstract record CoinbaseDerivativesResponse
    {
        [JsonPropertyName("error")]
        public CoinbaseDerivativesError? Error { get; set; }
    }

    internal sealed record CoinbaseDerivativesResponse<T> : CoinbaseDerivativesResponse
    {
        private T? _result;

        internal bool HasResult { get; private set; }

        [JsonPropertyName("result")]
        public T? Result
        {
            get => _result;
            set
            {
                _result = value;
                HasResult = true;
            }
        }
    }

    [JsonConverter(typeof(CoinbaseDerivativesLeverageResultConverter))]
    internal sealed class CoinbaseDerivativesLeverageResult(CoinbaseDerivativesLeverageDetails[] items)
    {
        public CoinbaseDerivativesLeverageDetails[] Items { get; } = items;
    }

    internal sealed record CoinbaseDerivativesError
    {
        [JsonPropertyName("code")]
        public int Code { get; set; }

        [JsonPropertyName("message")]
        public string? Message { get; set; }
    }

    internal sealed record CoinbaseDerivativesCancelOnDisconnectStatus
    {
        [JsonPropertyName("enabled")]
        public bool Enabled { get; set; }
    }

    internal sealed record CoinbaseDerivativesAccessToken
    {
        [JsonPropertyName("access_token")]
        public string AccessToken { get; set; } = string.Empty;

        [JsonPropertyName("expires_in")]
        public int ExpiresIn { get; set; }
    }
}
