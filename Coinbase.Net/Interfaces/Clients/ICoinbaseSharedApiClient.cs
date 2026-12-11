using Coinbase.Net.Interfaces.Clients.AdvancedTradeApi;
using Coinbase.Net.Interfaces.Clients.GlobalDerivativesApi;
using CryptoExchange.Net.SharedApis;

namespace Coinbase.Net.Interfaces.Clients
{
    /// <summary>
    /// Client for the shared REST and WebSocket API implementations of Coinbase
    /// </summary>
    public interface ICoinbaseSharedApiClient : ISharedApiClientBase
    {
        /// <summary>
        /// REST shared API implementations
        /// </summary>
        ICoinbaseRestClientAdvancedTradeSharedApi AdvancedTradeRest { get; }

        /// <summary>
        /// Global Derivatives Shared REST API
        /// </summary>
        ICoinbaseRestClientGlobalDerivativesSharedApi GlobalDerivativesRest { get; }

        /// <summary>
        /// WebSocket shared API implementations
        /// </summary>
        ICoinbaseSocketClientAdvancedTradeSharedApi AdvancedTradeSocket { get; }

        /// <summary>
        /// Global Derivatives Shared WebSocket API
        /// </summary>
        ICoinbaseSocketClientGlobalDerivativesSharedApi GlobalDerivativesSocket { get; }
    }
}
