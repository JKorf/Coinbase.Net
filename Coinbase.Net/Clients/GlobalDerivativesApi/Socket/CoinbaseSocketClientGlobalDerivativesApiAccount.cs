using Coinbase.Net.Interfaces.Clients.GlobalDerivativesApi;
using Coinbase.Net.Objects.Models;
using CryptoExchange.Net.Objects;
using CryptoExchange.Net.Objects.Sockets;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Coinbase.Net.Clients.GlobalDerivativesApi
{
    internal class CoinbaseSocketClientGlobalDerivativesApiAccount : ICoinbaseSocketClientGlobalDerivativesApiAccount
    {
        private readonly CoinbaseSocketClientGlobalDerivativesApi _baseClient;

        public CoinbaseSocketClientGlobalDerivativesApiAccount(CoinbaseSocketClientGlobalDerivativesApi baseClient)
        {
            _baseClient = baseClient;
        }

        /// <inheritdoc />
        public Task<WebSocketResult<UpdateSubscription>> SubscribeToPortfolioUpdatesAsync(
            string asset,
            Action<DataEvent<CoinbaseDerivativesPortfolioUpdate>> onMessage,
            CancellationToken ct = default)
            => _baseClient.SubscribeChannelAsync(
                $"user.portfolio.{asset}",
                onMessage,
                ct,
                authenticated: true);

        /// <inheritdoc />
        public Task<WebSocketResult<UpdateSubscription>> SubscribeToIsolatedPortfolioUpdatesAsync(
            string asset,
            Action<DataEvent<CoinbaseDerivativesPortfolioUpdate>> onMessage,
            CancellationToken ct = default)
            => _baseClient.SubscribeChannelAsync(
                $"user.isolated.portfolio.{asset}",
                onMessage,
                ct,
                authenticated: true);
    }
}
