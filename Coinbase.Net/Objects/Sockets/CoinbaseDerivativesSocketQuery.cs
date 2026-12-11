using Coinbase.Net.Objects.Internal;
using CryptoExchange.Net.Clients;
using CryptoExchange.Net.Objects;
using CryptoExchange.Net.Objects.Errors;
using CryptoExchange.Net.Sockets;
using CryptoExchange.Net.Sockets.Default;
using CryptoExchange.Net.Sockets.Default.Routing;
using System;
using System.Globalization;
using System.Text.Json.Serialization;

namespace Coinbase.Net.Objects.Sockets
{
    internal class CoinbaseDerivativesSocketQuery<T> : Query<T>
    {
        private readonly SocketApiClient _client;
        private readonly bool _authentication;

        public CoinbaseDerivativesSocketQuery(SocketApiClient client, string method, Parameters? parameters, bool authenticated)
            : base(new CoinbaseDerivativesSocketRequest { Method = method, Parameters = parameters }, authenticated)
        {
            _client = client;
            _authentication = method == "public/auth";
            ((CoinbaseDerivativesSocketRequest)Request).Id = Id;

            MessageRouter = MessageRouter.CreateForQuery<CoinbaseDerivativesResponse<T>, T>(
                Id.ToString(CultureInfo.InvariantCulture), HandleMessage);
        }

        protected virtual CallResult<T> HandleResult(T result, string? originalData)
            => CallResult.Ok(result, originalData);

        private CallResult<T> HandleMessage(SocketConnection connection, DateTime receiveTime, string? originalData, CoinbaseDerivativesResponse<T> message)
        {
            if (_authentication)
                originalData = null;

            if (message.Error != null)
                return CallResult.Fail<T>(new ServerError(message.Error.Code, _client.GetErrorInfo(message.Error.Code, _authentication ? null : message.Error.Message)), originalData);

            if (!message.HasResult || message.Result == null)
                return CallResult.Fail<T>(new DeserializeError("Missing result in Global Derivatives WebSocket reply"), originalData);

            if (_authentication && message.Result is CoinbaseDerivativesAccessToken token && (string.IsNullOrEmpty(token.AccessToken) || token.ExpiresIn <= 0))
                return CallResult.Fail<T>(new DeserializeError("Missing or invalid gateway access token"));

            return HandleResult(message.Result, originalData);
        }
    }

    internal sealed class CoinbaseDerivativesSocketRequest
    {
        [JsonPropertyName("jsonrpc")]
        public string Version => "2.0";

        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("method")]
        public string Method { get; set; } = string.Empty;

        [JsonPropertyName("params")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public Parameters? Parameters { get; set; }
    }
}
