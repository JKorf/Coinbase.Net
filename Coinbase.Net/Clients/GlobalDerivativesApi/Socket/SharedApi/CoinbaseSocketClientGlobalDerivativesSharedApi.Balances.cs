using CryptoExchange.Net.Objects;
using CryptoExchange.Net.Objects.Sockets;
using CryptoExchange.Net.SharedApis;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Coinbase.Net.Clients.GlobalDerivativesApi
{
    internal partial class CoinbaseSocketClientGlobalDerivativesSharedApi
    {
        #region Subscribe Balances

        public SubscribeBalanceOptions SubscribeBalanceOptions { get; } = new SubscribeBalanceOptions(_exchangeName, true);

        public Task<WebSocketResult<UpdateSubscription>> SubscribeToBalanceUpdatesAsync(
            SubscribeBalancesRequest request,
            Action<DataEvent<SharedBalance[]>> handler,
            CancellationToken ct)
        {
            var validationError = SubscribeBalanceOptions.ValidateRequest(request, this);
            if (validationError != null)
                return Task.FromResult(WebSocketResult.Fail<UpdateSubscription>(Exchange, validationError));

            return _api.Account.SubscribeToPortfolioUpdatesAsync(
                "any",
                update =>
                {
                    if (string.IsNullOrEmpty(update.Data.Asset))
                        return;

                    handler(update.ToType<SharedBalance[]>([
                        new SharedBalance(SupportedTradingModes, update.Data.Asset, update.Data.AvailableWithdrawalFunds, update.Data.Balance)
                    ]));
                },
                ct);
        }

        #endregion
    }
}
