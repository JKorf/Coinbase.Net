using Coinbase.Net.Interfaces.Clients;
using Coinbase.Net.Interfaces.Clients.AdvancedTradeApi;
using Coinbase.Net.Interfaces.Clients.GlobalDerivativesApi;
using Coinbase.Net.Objects.Options;
using CryptoExchange.Net.SharedApis;
using Microsoft.Extensions.Options;

namespace Coinbase.Net.Clients
{
    /// <inheritdoc />
    public class CoinbaseSharedApiClient : SharedApiClientBase, ICoinbaseSharedApiClient
    {
        /// <inheritdoc />
        public ICoinbaseRestClientAdvancedTradeSharedApi AdvancedTradeRest { get; }
        /// <inheritdoc />
        public ICoinbaseRestClientGlobalDerivativesSharedApi GlobalDerivativesRest { get; }
        /// <inheritdoc />
        public ICoinbaseSocketClientAdvancedTradeSharedApi AdvancedTradeSocket { get; }

        /// <inheritdoc />
        public ICoinbaseSocketClientGlobalDerivativesSharedApi GlobalDerivativesSocket { get; }

        /// <summary>
        /// ctor
        /// </summary>
        public CoinbaseSharedApiClient(
            ICoinbaseRestClient restClient,
            ICoinbaseSocketClient socketClient,
            IOptions<CoinbaseOptions> options)
            : base(options.Value.SharedApi.PreferredTransport,
                  restClient.AdvancedTradeApi.SharedApi,
                  restClient.GlobalDerivativesApi.SharedApi,
                  socketClient.AdvancedTradeApi.SharedApi,
                  socketClient.GlobalDerivativesApi.SharedApi
                  )
        {
            AdvancedTradeRest = restClient.AdvancedTradeApi.SharedApi;
            GlobalDerivativesRest = restClient.GlobalDerivativesApi.SharedApi;
            AdvancedTradeSocket = socketClient.AdvancedTradeApi.SharedApi;
            GlobalDerivativesSocket = socketClient.GlobalDerivativesApi.SharedApi;
        }
    }
}
