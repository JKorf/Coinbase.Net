using CryptoExchange.Net.SharedApis;
using System;
using System.Collections.Generic;
using Coinbase.Net.Interfaces.Clients.AdvancedTradeApi;
using System.Threading.Tasks;
using System.Threading;
using System.Linq;
using CryptoExchange.Net.Objects;
using CryptoExchange.Net;
using Coinbase.Net.Enums;
using CryptoExchange.Net.Objects.Errors;
using Coinbase.Net.Objects.Models;

namespace Coinbase.Net.Clients.AdvancedTradeApi
{
    internal partial class CoinbaseRestClientAdvancedTradeSharedApi
    {
        #region Get Balances

        async Task<IExchangeCallResult<SharedBalance[]>> IGetBalances.GetBalancesAsync(GetBalancesRequest request, CancellationToken ct)
            => await GetBalancesAsync(request, ct).ConfigureAwait(false);

        public GetBalancesOptions GetBalancesOptions { get; } = new GetBalancesOptions(_exchangeName, AccountTypeFilter.Spot, AccountTypeFilter.Futures)
        {
            SupportedTradingModeOverrides = [TradingMode.Spot, TradingMode.DeliveryLinear]
        };

        public async Task<HttpResult<SharedBalance[]>> GetBalancesAsync(GetBalancesRequest request, CancellationToken ct)
        {
            var validationError = GetBalancesOptions.ValidateRequest(request, this);
            if (validationError != null)
                return HttpResult.Fail<SharedBalance[]>(Exchange, validationError);

            if (request.AccountType is { } accountType && accountType != SharedAccountType.Spot && accountType != SharedAccountType.DeliveryLinearFutures)
                return HttpResult.Fail<SharedBalance[]>(Exchange, ArgumentError.Invalid(nameof(request.AccountType), "Expected a spot or US futures account"));

            if (request.AccountType == SharedAccountType.Spot || request.AccountType == null)
            {
                var result = await _api.Account.GetAccountsAsync(ct: ct).ConfigureAwait(false);
                if (!result.Success)
                    return HttpResult.Fail<SharedBalance[]>(result);

                return HttpResult.Ok(result, result.Data.Accounts.Where(x => x.Type == AccountType.Crypto || x.Type == AccountType.Fiat).Select(x => 
                    new SharedBalance(
                        TradingMode.Spot,
                        x.Asset,
                        x.AvailableBalance.Value,
                        x.AvailableBalance.Value + x.HoldBalance.Value)).ToArray());
            }
            else
            {
                // Delivery futures
                var result = await _api.Account.GetFuturesBalanceSummaryAsync(ct: ct).ConfigureAwait(false);
                if (!result.Success)
                    return HttpResult.Fail<SharedBalance[]>(result);

                return HttpResult.Ok(result, new[] { 
                    new SharedBalance(
                        TradingMode.DeliveryLinear,
                        result.Data.CfmUsdBalance.Asset,
                        result.Data.CfmUsdBalance.Value,
                        result.Data.TotalUsdBalance.Value) });
            }
        }

        #endregion

    }
}
