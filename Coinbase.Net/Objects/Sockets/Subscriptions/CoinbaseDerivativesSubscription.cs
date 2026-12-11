using Coinbase.Net.Objects.Internal;
using CryptoExchange.Net.Clients;
using CryptoExchange.Net.Objects;
using CryptoExchange.Net.Sockets;
using CryptoExchange.Net.Sockets.Default;
using CryptoExchange.Net.Sockets.Default.Routing;
using Microsoft.Extensions.Logging;
using System;

namespace Coinbase.Net.Objects.Sockets.Subscriptions
{
    internal sealed class CoinbaseDerivativesSubscription<T> : Subscription
    {
        private readonly SocketApiClient _client;
        private readonly string _channel;
        private readonly Action<DateTime, string?, T> _handler;

        public CoinbaseDerivativesSubscription(SocketApiClient client, ILogger logger, string channel, Action<DateTime, string?, T> handler, bool authenticated)
            : base(logger, authenticated)
        {
            _client = client;
            _channel = channel;
            _handler = handler;

            MessageRouter = MessageRouter.Create(
                MessageRoute.CreateForEvent<CoinbaseDerivativesNotification<T>>(channel, HandleMessage));
        }

        protected override Query GetSubQuery(SocketConnection connection)
            => new CoinbaseDerivativesSubscriptionQuery(_client, Authenticated ? "private/subscribe" : "public/subscribe", _channel, Authenticated);

        protected override Query GetUnsubQuery(SocketConnection connection)
            => new CoinbaseDerivativesSubscriptionQuery(_client, Authenticated ? "private/unsubscribe" : "public/unsubscribe", _channel, Authenticated);

        private CallResult HandleMessage(SocketConnection connection, DateTime receiveTime, string? originalData, CoinbaseDerivativesNotification<T> message)
        {
            var parameters = message.Parameters;
            if (parameters is null || parameters.Data is null)
                return CallResult.Fail(new DeserializeError("Missing data in Global Derivatives subscription notification"));

            _handler(receiveTime, originalData, parameters.Data);
            return CallResult.Ok();
        }
    }
}
