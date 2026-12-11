using CryptoExchange.Net.Interfaces.Clients;
using System;

namespace Coinbase.Net.Interfaces.Clients.GlobalDerivativesApi
{
    /// <summary>
    /// Global Derivatives WebSocket API
    /// </summary>
    public interface ICoinbaseSocketClientGlobalDerivativesApi : ISocketApiClient<CoinbaseCredentials>, IDisposable
    {
        /// <summary>
        /// Account endpoints
        /// </summary>
        ICoinbaseSocketClientGlobalDerivativesApiAccount Account { get; }

        /// <summary>
        /// Market data endpoints
        /// </summary>
        ICoinbaseSocketClientGlobalDerivativesApiExchangeData ExchangeData { get; }

        /// <summary>
        /// Trading endpoints
        /// </summary>
        ICoinbaseSocketClientGlobalDerivativesApiTrading Trading { get; }

        /// <summary>
        /// [V2] Gets the aggregate Shared API interface. Shared APIs provide a common,
        /// exchange-independent contract for accessing functionality across different
        /// exchange client libraries.
        /// </summary>
        public ICoinbaseSocketClientGlobalDerivativesSharedApi SharedApi { get; }
    }
}
