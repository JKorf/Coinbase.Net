using Coinbase.Net.Objects.Internal;
using CryptoExchange.Net.Converters.SystemTextJson;
using CryptoExchange.Net.Converters.SystemTextJson.MessageHandlers;
using CryptoExchange.Net.Objects;
using CryptoExchange.Net.Objects.Errors;
using System.Globalization;
using System.IO;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Threading.Tasks;

namespace Coinbase.Net.Clients.MessageHandlers
{
    internal class CoinbaseDerivativesRestMessageHandler : JsonRestMessageHandler
    {
        internal static readonly ErrorMapping Errors = new ErrorMapping(
            [
                new ErrorInfo(ErrorType.Unauthorized, false, "Invalid gateway credentials or insufficient permissions", "13004", "13009"),
                new ErrorInfo(ErrorType.InvalidParameter, false, "Invalid parameter", "-32602", "11030"),
                new ErrorInfo(ErrorType.InsufficientBalance, false, "Insufficient balance", "10009"),
                new ErrorInfo(ErrorType.RateLimitRequest, true, "Too many requests", "10028"),
            ]);

        public override JsonSerializerOptions Options { get; } = SerializerOptions.WithConverters(CoinbaseExchange._serializerContext);

        public override Error? CheckDeserializedResponse<T>(HttpResponseHeaders responseHeaders, T result)
            => result is CoinbaseDerivativesResponse { Error: { } error } ? CreateError(error.Code, error.Message) : null;

        public override async ValueTask<Error> ParseErrorResponse(int httpStatusCode, HttpResponseHeaders responseHeaders, Stream responseStream)
        {
            var (error, document) = await GetJsonDocument(responseStream).ConfigureAwait(false);
            if (error != null)
                return error;

            using var response = document!;
            if (response.RootElement.ValueKind == JsonValueKind.Object
                && response.RootElement.TryGetProperty("error", out var rpcError)
                && rpcError.ValueKind == JsonValueKind.Object
                && rpcError.TryGetProperty("code", out var code)
                && code.ValueKind == JsonValueKind.Number
                && code.TryGetInt32(out var errorCode))
            {
                var message = rpcError.TryGetProperty("message", out var value) && value.ValueKind == JsonValueKind.String ? value.GetString() : null;
                return CreateError(errorCode, message);
            }

            return new ServerError(ErrorInfo.Unknown);
        }

        private static ServerError CreateError(int code, string? message)
        {
            var key = code.ToString(CultureInfo.InvariantCulture);
            return new ServerError(key, Errors.GetErrorInfo(key, message));
        }
    }
}
