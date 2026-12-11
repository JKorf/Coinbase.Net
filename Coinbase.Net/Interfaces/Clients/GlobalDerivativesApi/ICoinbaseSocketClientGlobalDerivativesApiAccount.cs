using Coinbase.Net.Objects.Models;
using CryptoExchange.Net.Objects;
using CryptoExchange.Net.Objects.Sockets;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Coinbase.Net.Interfaces.Clients.GlobalDerivativesApi
{
    /// <summary>
    /// Global Derivatives Account subscriptions
    /// </summary>
    public interface ICoinbaseSocketClientGlobalDerivativesApiAccount
    {
        /// <summary>
        /// Subscribe to portfolio updates
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.cdp.coinbase.com/api-reference/coinbase-deribit-app-api/websocket/user/userportfoliocurrency" /><br />
        /// Endpoint:<br />
        /// WSS user.portfolio.{asset}
        /// </para>
        /// </summary>
        /// <param name="asset">The asset filter or any for all assets</param>
        /// <param name="onMessage">The update handler</param>
        /// <param name="ct">The cancellation token</param>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToPortfolioUpdatesAsync(
            string asset,
            Action<DataEvent<CoinbaseDerivativesPortfolioUpdate>> onMessage,
            CancellationToken ct = default);

        /// <summary>
        /// Subscribe to isolated-margin portfolio updates
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.cdp.coinbase.com/api-reference/coinbase-deribit-app-api/websocket/user/userisolatedportfoliocurrency" /><br />
        /// Endpoint:<br />
        /// WSS user.isolated.portfolio.{asset}
        /// </para>
        /// </summary>
        /// <param name="asset">The asset filter or any for all assets</param>
        /// <param name="onMessage">The update handler</param>
        /// <param name="ct">The cancellation token</param>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToIsolatedPortfolioUpdatesAsync(
            string asset,
            Action<DataEvent<CoinbaseDerivativesPortfolioUpdate>> onMessage,
            CancellationToken ct = default);
    }
}
