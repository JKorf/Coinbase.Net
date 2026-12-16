using Coinbase.Net.Clients.MessageHandlers;
using Coinbase.Net.Interfaces.Clients.GlobalDerivativesApi;
using Coinbase.Net.Objects.Internal;
using Coinbase.Net.Objects.Options;
using Coinbase.Net.Objects.Sockets;
using Coinbase.Net.Objects.Sockets.Subscriptions;
using CryptoExchange.Net;
using CryptoExchange.Net.Clients;
using CryptoExchange.Net.Converters.MessageParsing.DynamicConverters;
using CryptoExchange.Net.Converters.SystemTextJson;
using CryptoExchange.Net.Interfaces;
using CryptoExchange.Net.Objects;
using CryptoExchange.Net.Objects.Errors;
using CryptoExchange.Net.Objects.Sockets;
using CryptoExchange.Net.SharedApis;
using CryptoExchange.Net.Sockets;
using CryptoExchange.Net.Sockets.Default;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using System;
using System.Net.WebSockets;
using System.Threading;
using System.Threading.Tasks;

namespace Coinbase.Net.Clients.GlobalDerivativesApi
{
    /// <inheritdoc cref="ICoinbaseSocketClientGlobalDerivativesApi" />
    internal class CoinbaseSocketClientGlobalDerivativesApi : SocketApiClient<CoinbaseEnvironment, CoinbaseAuthenticationProvider, CoinbaseCredentials>, ICoinbaseSocketClientGlobalDerivativesApi
    {
        #region fields
        private readonly Lazy<CoinbaseSocketClientGlobalDerivativesSharedApi> _sharedApi;
        private readonly string _privateAddress;

        protected override ErrorMapping ErrorMapping => CoinbaseDerivativesRestMessageHandler.Errors;
        #endregion

        #region Api clients
        /// <inheritdoc />
        public ICoinbaseSocketClientGlobalDerivativesApiAccount Account { get; }
        /// <inheritdoc />
        public ICoinbaseSocketClientGlobalDerivativesApiExchangeData ExchangeData { get; }
        /// <inheritdoc />
        public ICoinbaseSocketClientGlobalDerivativesApiTrading Trading { get; }
        #endregion

        #region constructor/destructor

        // The socket layer can log request and response contents, including gateway credentials.
        internal CoinbaseSocketClientGlobalDerivativesApi(
            ILoggerFactory? loggerFactory, 
            CoinbaseSocketOptions options) :
            base(
                loggerFactory,
                CoinbaseExchange.Metadata.Id,
                options.Environment.GlobalDerivativesSocketPublicAddress,
                options,
                options.GlobalDerivativesOptions)
        {
            Account = new CoinbaseSocketClientGlobalDerivativesApiAccount(this);
            ExchangeData = new CoinbaseSocketClientGlobalDerivativesApiExchangeData(this);
            Trading = new CoinbaseSocketClientGlobalDerivativesApiTrading(this);

            _privateAddress = options.Environment.GlobalDerivativesSocketPrivateAddress;
            _sharedApi = new(() => new CoinbaseSocketClientGlobalDerivativesSharedApi(this));
        }
        #endregion

        /// <inheritdoc />
        protected override IMessageSerializer CreateSerializer() => new SystemTextJsonMessageSerializer(SerializerOptions.WithConverters(CoinbaseExchange._serializerContext));
        /// <inheritdoc />
        public override ISocketMessageHandler CreateMessageConverter(WebSocketMessageType messageType) => new CoinbaseDerivativesSocketMessageHandler();

        /// <inheritdoc />
        protected override CoinbaseAuthenticationProvider CreateAuthenticationProvider(CoinbaseCredentials credentials)
            => new CoinbaseAuthenticationProvider(credentials);

        /// <inheritdoc />
        public ICoinbaseSocketClientGlobalDerivativesSharedApi SharedApi => _sharedApi.Value;

        /// <inheritdoc />
        protected override Task<Query?> GetAuthenticationRequestAsync(SocketConnection connection)
        {
            var parameters = new Parameters(ParameterSerializationSettings.Default);
            parameters.Add("grant_type", "coinbase_cdp");
            parameters.Add("token", AuthenticationProvider!.GenerateToken(DateTime.UtcNow, null));
            return Task.FromResult<Query?>(new CoinbaseDerivativesSocketQuery<CoinbaseDerivativesAccessToken>(this, "public/auth", parameters, false));
        }

        internal Task<QueryResult<T>> QueryAsync<T>(string method, Parameters parameters, CancellationToken ct, bool authenticated = false)
        {
            if (authenticated && AuthenticationProvider == null)
                return Task.FromResult(QueryResult.Fail<T>(Exchange, new NoApiCredentialsError()));

            // The public streams host handles subscriptions only.
            return QueryAsync(_privateAddress.AppendPath("/ws/api/v2"), new CoinbaseDerivativesSocketQuery<T>(this, method, parameters, authenticated), ct);
        }

        internal Task<WebSocketResult<UpdateSubscription>> SubscribeChannelAsync<T>(
            string channel,
            Action<DataEvent<T>> onMessage,
            CancellationToken ct,
            bool authenticated = false,
            string? symbol = null,
            Func<T, string?>? dataSymbol = null,
            Func<T, DateTime?>? timestamp = null,
            Func<T, SocketUpdateType>? updateType = null,
            Func<T, long>? sequenceNumber = null)
        {
            var subscription = new CoinbaseDerivativesSubscription<T>(this, _logger, channel, (receiveTime, originalData, data) =>
            {
                var update = new DataEvent<T>(CoinbaseExchange.Metadata.Id, data, receiveTime, originalData)
                    .WithStreamId(channel)
                    .WithSymbol(dataSymbol?.Invoke(data) ?? symbol)
                    .WithUpdateType(updateType?.Invoke(data) ?? SocketUpdateType.Update);
                if (timestamp != null)
                    update.WithDataTimestamp(timestamp(data), GetTimeOffset());
                if (sequenceNumber != null)
                    update.WithSequenceNumber(sequenceNumber(data));

                onMessage(update);
            }, authenticated);

            var address = (authenticated ? _privateAddress : BaseAddress).AppendPath("/ws/api/v2");
            return SubscribeAsync(address, subscription, ct);
        }

        /// <inheritdoc />
        public override string FormatSymbol(string baseAsset, string quoteAsset, TradingMode tradingMode, DateTime? deliverDate = null)
            => CoinbaseRestClientGlobalDerivativesApi.FormatGlobalDerivativesSymbol(baseAsset, quoteAsset, tradingMode);
    }
}
