using Coinbase.Net.Enums;
using CryptoExchange.Net.Objects;
using CryptoExchange.Net.SharedApis;
using System.Threading;
using System.Threading.Tasks;

namespace Coinbase.Net.Clients.GlobalDerivativesApi
{
    internal partial class CoinbaseRestClientGlobalDerivativesSharedApi
    {
        #region Get Fees

        public GetFeeOptions GetFeeOptions { get; } = new GetFeeOptions(_exchangeName, true);

        async Task<IExchangeCallResult<SharedFee>> IGetFees.GetFeesAsync(GetFeeRequest request, CancellationToken ct)
            => await GetFeesAsync(request, ct).ConfigureAwait(false);

        public async Task<HttpResult<SharedFee>> GetFeesAsync(GetFeeRequest request, CancellationToken ct)
        {
            var validationError = GetFeeOptions.ValidateRequest(request, this);
            if (validationError != null)
                return HttpResult.Fail<SharedFee>(Exchange, validationError);

            var result = await _api.ExchangeData.GetSymbolAsync(request.Symbol!.GetSymbol(FormatSymbol), ct).ConfigureAwait(false);
            if (!result.Success)
                return HttpResult.Fail<SharedFee>(result);

            var instrument = result.Data;
            var account = await _api.Account.GetAccountSummaryAsync(instrument.SettlementAsset ?? instrument.QuoteAsset, extended: true, ct: ct).ConfigureAwait(false);
            if (!account.Success)
                return HttpResult.Fail<SharedFee>(account);

            var maker = instrument.MakerCommission;
            var taker = instrument.TakerCommission;
            const string product = "perpetual";
            if (account.Data.Fees?.TryGetValue(instrument.IndexName, out var marketFees) == true
                && marketFees.TryGetValue(product, out var instrumentFees) && instrumentFees.Default is { } tradingFee)
            {
                maker = tradingFee.Type == CoinbaseDerivativesFeeType.Relative ? maker * tradingFee.Maker : tradingFee.Maker;
                taker = tradingFee.Type == CoinbaseDerivativesFeeType.Relative ? taker * tradingFee.Taker : tradingFee.Taker;
            }

            return maker.HasValue && taker.HasValue
                ? HttpResult.Ok(account, new SharedFee(maker.Value * 100, taker.Value * 100))
                : HttpResult.Fail<SharedFee>(account, new DeserializeError("Coinbase did not return trading fees for this symbol"));
        }

        #endregion
    }
}
