using System.Text.Json.Serialization;

namespace Coinbase.Net.Objects.Internal
{
    internal sealed record CoinbaseDerivativesNotification<T>
    {
        [JsonPropertyName("params")]
        public CoinbaseDerivativesNotificationParameters<T>? Parameters { get; set; }
    }

    internal sealed record CoinbaseDerivativesNotificationParameters<T>
    {
        [JsonPropertyName("data")]
        public T? Data { get; set; }
    }
}
