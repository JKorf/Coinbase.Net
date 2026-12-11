using CryptoExchange.Net.Objects;
using CryptoExchange.Net.SharedApis;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Coinbase.Net.Clients.GlobalDerivativesApi
{
    internal partial class CoinbaseRestClientGlobalDerivativesSharedApi
    {
        #region Get Balances

        public GetBalancesOptions GetBalancesOptions { get; } = new GetBalancesOptions(_exchangeName, AccountTypeFilter.Futures);

        async Task<IExchangeCallResult<SharedBalance[]>> IGetBalances.GetBalancesAsync(GetBalancesRequest request, CancellationToken ct)
            => await GetBalancesAsync(request, ct).ConfigureAwait(false);

        public async Task<HttpResult<SharedBalance[]>> GetBalancesAsync(GetBalancesRequest request, CancellationToken ct)
        {
            var validationError = GetBalancesOptions.ValidateRequest(request, this);
            if (validationError != null)
                return HttpResult.Fail<SharedBalance[]>(Exchange, validationError);

            if (request.AccountType is { } accountType && accountType != SharedAccountType.PerpetualLinearFutures)
                return HttpResult.Fail<SharedBalance[]>(Exchange, ArgumentError.Invalid(nameof(request.AccountType), "Expected a linear perpetual futures account"));

            var result = await _api.Account.GetAccountSummariesAsync(ct: ct).ConfigureAwait(false);
            if (!result.Success)
                return HttpResult.Fail<SharedBalance[]>(result);

            return HttpResult.Ok(result, result.Data.Summaries.Select(x =>
                new SharedBalance(
                    TradingMode.PerpetualLinear,
                    x.Asset,
                    x.AvailableWithdrawalFunds,
                    x.Balance)).ToArray());
        }

        #endregion
    }
}
