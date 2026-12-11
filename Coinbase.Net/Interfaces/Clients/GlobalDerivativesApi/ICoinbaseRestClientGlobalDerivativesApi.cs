using CryptoExchange.Net.Authentication;
using CryptoExchange.Net.Interfaces.Clients;

namespace Coinbase.Net.Interfaces.Clients.GlobalDerivativesApi
{
    /// <summary>
    /// Coinbase Advanced Trade Global Derivatives API
    /// </summary>
    public interface ICoinbaseRestClientGlobalDerivativesApi : IRestApiClient<CoinbaseCredentials>
    {
        /// <summary>
        /// Account, margin and transfer endpoints
        /// </summary>
        ICoinbaseRestClientGlobalDerivativesApiAccount Account { get; }

        /// <summary>
        /// Market and system data endpoints
        /// </summary>
        ICoinbaseRestClientGlobalDerivativesApiExchangeData ExchangeData { get; }

        /// <summary>
        /// Trading endpoints
        /// </summary>
        ICoinbaseRestClientGlobalDerivativesApiTrading Trading { get; }

        /// <summary>
        /// Shared REST capabilities for Global Derivatives
        /// </summary>
        ICoinbaseRestClientGlobalDerivativesSharedApi SharedApi { get; }
    }
}
