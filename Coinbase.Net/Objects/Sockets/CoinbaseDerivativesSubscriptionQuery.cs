using CryptoExchange.Net.Clients;
using CryptoExchange.Net.Objects;
using CryptoExchange.Net.Objects.Errors;
using System.Linq;

namespace Coinbase.Net.Objects.Sockets
{
    internal sealed class CoinbaseDerivativesSubscriptionQuery : CoinbaseDerivativesSocketQuery<string[]>
    {
        private readonly string _channel;

        public CoinbaseDerivativesSubscriptionQuery(SocketApiClient client, string method, string channel, bool authenticated)
            : base(client, method, GetParameters(channel), authenticated)
        {
            _channel = channel;
        }

        protected override CallResult<string[]> HandleResult(string[] result, string? originalData)
        {
            if (!result.Contains(_channel))
            {
                return CallResult.Fail<string[]>(new ServerError(ErrorInfo.Unknown with
                {
                    Message = $"Coinbase did not confirm subscription channel {_channel}"
                }), originalData);
            }

            return CallResult.Ok(result, originalData);
        }

        private static Parameters GetParameters(string channel)
        {
            var parameters = new Parameters(ParameterSerializationSettings.Default);
            parameters.AddRaw("channels", new[] { channel });
            return parameters;
        }
    }
}
