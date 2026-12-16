using Coinbase.Net.Clients.MessageHandlers;
using Coinbase.Net.Interfaces.Clients.GlobalDerivativesApi;
using Coinbase.Net.Objects.Internal;
using Coinbase.Net.Objects.Options;
using CryptoExchange.Net;
using CryptoExchange.Net.Authentication;
using CryptoExchange.Net.Clients;
using CryptoExchange.Net.Converters.MessageParsing.DynamicConverters;
using CryptoExchange.Net.Converters.SystemTextJson;
using CryptoExchange.Net.Interfaces;
using CryptoExchange.Net.Objects;
using CryptoExchange.Net.Objects.Errors;
using CryptoExchange.Net.SharedApis;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace Coinbase.Net.Clients.GlobalDerivativesApi
{
    /// <inheritdoc cref="ICoinbaseRestClientGlobalDerivativesApi" />
    internal class CoinbaseRestClientGlobalDerivativesApi : RestApiClient<CoinbaseEnvironment, CoinbaseAuthenticationProvider, CoinbaseCredentials>, ICoinbaseRestClientGlobalDerivativesApi
    {
        #region fields
        private readonly Lazy<CoinbaseRestClientGlobalDerivativesSharedApi> _sharedApi;

        internal const string ApiPath = "/api/v2/";

        private static readonly RequestDefinitionCache _definitions = new RequestDefinitionCache();
        private readonly SemaphoreSlim _accessTokenLock = new SemaphoreSlim(1, 1);
        private CoinbaseAuthenticationProvider? _tokenProvider;
        private string? _accessToken;
        private DateTime _tokenRefreshTime;

        protected override IRestMessageHandler MessageHandler { get; } = new CoinbaseDerivativesRestMessageHandler();

        #endregion

        #region Api clients

        /// <inheritdoc />
        public ICoinbaseRestClientGlobalDerivativesApiAccount Account { get; }
        /// <inheritdoc />
        public ICoinbaseRestClientGlobalDerivativesApiExchangeData ExchangeData { get; }
        /// <inheritdoc />
        public ICoinbaseRestClientGlobalDerivativesApiTrading Trading { get; }
        /// <inheritdoc />
        public ICoinbaseRestClientGlobalDerivativesSharedApi SharedApi => _sharedApi.Value;

        #endregion

        #region constructor/destructor

        internal CoinbaseRestClientGlobalDerivativesApi(
            CoinbaseRestClient baseClient,
            ILoggerFactory? loggerFactory, 
            HttpClient? httpClient, 
            CoinbaseRestOptions options)
            : base(
                loggerFactory,
                CoinbaseExchange.Metadata.Id,
                httpClient,
                options.Environment.GlobalDerivativesRestClientAddress,
                options,
                options.GlobalDerivativesOptions)
        {
            Account = new CoinbaseRestClientGlobalDerivativesApiAccount(this);
            ExchangeData = new CoinbaseRestClientGlobalDerivativesApiExchangeData(this);
            Trading = new CoinbaseRestClientGlobalDerivativesApiTrading(this);
            _sharedApi = new(() => new CoinbaseRestClientGlobalDerivativesSharedApi(this));

            StandardRequestHeaders = new Dictionary<string, string>
            {
                { "User-Agent", "CryptoExchange.Net/" + baseClient.CryptoExchangeLibVersion }
            };
        }

        #endregion

        /// <inheritdoc />
        protected override IMessageSerializer CreateSerializer() => new SystemTextJsonMessageSerializer(SerializerOptions.WithConverters(CoinbaseExchange._serializerContext));

        /// <inheritdoc />
        protected override CoinbaseAuthenticationProvider CreateAuthenticationProvider(CoinbaseCredentials credentials)
            => new CoinbaseAuthenticationProvider(credentials);

        /// <inheritdoc />
        public override string FormatSymbol(string baseAsset, string quoteAsset, TradingMode tradingMode, DateTime? deliverTime = null)
            => FormatGlobalDerivativesSymbol(baseAsset, quoteAsset, tradingMode);

        internal static string FormatGlobalDerivativesSymbol(string baseAsset, string quoteAsset, TradingMode tradingMode)
        {
            if (tradingMode != TradingMode.PerpetualLinear)
                throw new ArgumentException("Global Derivatives symbol formatting supports linear perpetuals", nameof(tradingMode));

            baseAsset = CoinbaseExchange.AssetAliases.CommonToExchangeName(baseAsset.ToUpperInvariant());
            quoteAsset = CoinbaseExchange.AssetAliases.CommonToExchangeName(quoteAsset.ToUpperInvariant());
            return $"{baseAsset}_{quoteAsset}-PERPETUAL";
        }

        internal async Task<HttpResult<T>> SendAsync<T>(RequestDefinition definition, Parameters parameters, CancellationToken ct)
        {
            if (definition.Path.StartsWith(ApiPath + "public/", StringComparison.Ordinal))
                return await SendRpcAsync<T>(definition, parameters, null, ct).ConfigureAwait(false);

            var provider = AuthenticationProvider;
            if (provider == null)
                return HttpResult.Fail<T>(Exchange, new NoApiCredentialsError());

            try
            {
                var token = await GetAccessTokenAsync(provider, null, ct).ConfigureAwait(false);
                if (!token.Success)
                    return HttpResult.Fail<T>(Exchange, token.Error!);

                var result = await SendRpcAsync<T>(definition, parameters, token.Data, ct).ConfigureAwait(false);
                // The gateway rejects these tokens before executing the method.
                if (result.Error?.Code is not (13004 or 13009))
                    return result;

                var refreshedToken = await GetAccessTokenAsync(provider, token.Data, ct).ConfigureAwait(false);
                if (!refreshedToken.Success)
                    return HttpResult.Fail<T>(Exchange, refreshedToken.Error!);

                return await SendRpcAsync<T>(definition, parameters, refreshedToken.Data, ct).ConfigureAwait(false);
            }
            catch (OperationCanceledException) when (ct.IsCancellationRequested)
            {
                return HttpResult.Fail<T>(Exchange, new CancellationRequestedError());
            }
        }

        private async Task<HttpResult<string>> GetAccessTokenAsync(CoinbaseAuthenticationProvider provider, string? rejectedToken, CancellationToken ct)
        {
            await _accessTokenLock.WaitAsync(ct).ConfigureAwait(false);
            try
            {
                if (_accessToken != null && _tokenProvider == provider && _tokenRefreshTime > DateTime.UtcNow && _accessToken != rejectedToken)
                    return new HttpResult<string>(Exchange, _accessToken, null);

                _accessToken = null;
                var parameters = new Parameters(ParameterSerializationSettings.Default);
                parameters.Add("grant_type", "coinbase_cdp");
                parameters.Add("token", provider.GenerateToken(DateTime.UtcNow, null));

                var request = _definitions.GetOrCreate(HttpMethod.Post, BaseAddress, ApiPath + "public/auth");
                var result = await SendRpcAsync<CoinbaseDerivativesAccessToken>(request, parameters, null, ct).ConfigureAwait(false);
                if (!result.Success)
                {
                    if (result.Error is not ServerError serverError)
                        return HttpResult.Fail<string>(Exchange, result.Error!);

                    var errorInfo = new ErrorInfo(serverError.ErrorType, "Coinbase Global Derivatives authentication failed");
                    return HttpResult.Fail<string>(Exchange, new ServerError(serverError.ErrorCode ?? string.Empty, errorInfo));
                }

                if (string.IsNullOrEmpty(result.Data.AccessToken) || result.Data.ExpiresIn <= 0)
                    return HttpResult.Fail<string>(Exchange, new DeserializeError("Missing or invalid gateway access token"));

                _tokenProvider = provider;
                _accessToken = result.Data.AccessToken;
                _tokenRefreshTime = DateTime.UtcNow.AddSeconds(result.Data.ExpiresIn * 0.8);
                return new HttpResult<string>(Exchange, _accessToken, null);
            }
            finally
            {
                _accessTokenLock.Release();
            }
        }

        private async Task<HttpResult<T>> SendRpcAsync<T>(RequestDefinition definition, Parameters parameters, string? accessToken, CancellationToken ct)
        {
            var body = parameters;
            if (definition.Method == HttpMethod.Post)
            {
                body = new Parameters(ParameterSerializationSettings.Default);
                body.Add("jsonrpc", "2.0");
                body.Add("id", ExchangeHelpers.NextId());
                body.Add("method", definition.Path.Substring(ApiPath.Length));
                body.Add("params", parameters);
            }

            var headers = accessToken == null ? null : new Dictionary<string, string> { ["Authorization"] = "Bearer " + accessToken };

            var result = await base.SendAsync<CoinbaseDerivativesResponse<T>>(definition, body, ct, headers).ConfigureAwait(false);
            result.RequestHeaders?.Remove("Authorization");
            if (!result.Success)
                return HttpResult.Fail<T>(result);

            if (!result.Data.HasResult || result.Data.Result is null && Nullable.GetUnderlyingType(typeof(T)) == null)
                return HttpResult.Fail<T>(result, new DeserializeError("Missing JSON-RPC result"));

            return HttpResult.Ok(result, result.Data.Result!);
        }
    }
}
