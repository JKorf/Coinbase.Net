using CryptoExchange.Net.Objects;
using CryptoExchange.Net.SharedApis;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Coinbase.Net.Clients.GlobalDerivativesApi
{
    internal partial class CoinbaseRestClientGlobalDerivativesSharedApi
    {
        #region Get Leverage

        async Task<IExchangeCallResult<SharedLeverage>> IGetLeverage.GetLeverageAsync(GetLeverageRequest request, CancellationToken ct)
            => await GetLeverageAsync(request, ct).ConfigureAwait(false);

        public SharedLeverageSettingMode LeverageSettingType => SharedLeverageSettingMode.PerSymbol;

        public GetLeverageOptions GetLeverageOptions { get; } = new GetLeverageOptions(_exchangeName, true)
        {
            ParameterRuleOverrides = [RequestParameterRuleOverride<GetLeverageRequest>.NotSupported(x => x.PositionSide)]
        };

        public async Task<HttpResult<SharedLeverage>> GetLeverageAsync(GetLeverageRequest request, CancellationToken ct)
        {
            var validationError = GetLeverageOptions.ValidateRequest(request, this);
            if (validationError != null)
                return HttpResult.Fail<SharedLeverage>(Exchange, validationError);

            var symbol = request.Symbol!.GetSymbol(FormatSymbol);
            var result = await _api.Account.GetLeverageAsync(symbol, isolated: request.MarginMode == null ? null : request.MarginMode == SharedMarginMode.Isolated, ct: ct).ConfigureAwait(false);
            if (!result.Success)
                return HttpResult.Fail<SharedLeverage>(result);

            var leverage = result.Data.FirstOrDefault(x => x.Symbol == symbol);
            return leverage == null
                ? HttpResult.Fail<SharedLeverage>(result, new DeserializeError("The gateway did not return leverage for the requested symbol"))
                : HttpResult.Ok(result, new SharedLeverage(leverage.Leverage ?? leverage.MaxLeverage) { MarginMode = request.MarginMode });
        }

        #endregion

        #region Set Leverage

        async Task<IExchangeCallResult<SharedLeverage>> ISetLeverage.SetLeverageAsync(SetLeverageRequest request, CancellationToken ct)
            => await SetLeverageAsync(request, ct).ConfigureAwait(false);

        public SetLeverageOptions SetLeverageOptions { get; } = new SetLeverageOptions(_exchangeName)
        {
            ParameterRuleOverrides = [RequestParameterRuleOverride<SetLeverageRequest>.NotSupported(x => x.Side)]
        };

        public async Task<HttpResult<SharedLeverage>> SetLeverageAsync(SetLeverageRequest request, CancellationToken ct)
        {
            var validationError = SetLeverageOptions.ValidateRequest(request, this);
            if (validationError != null)
                return HttpResult.Fail<SharedLeverage>(Exchange, validationError);

            var result = await _api.Trading.SetLeverageAsync(
                request.Symbol!.GetSymbol(FormatSymbol),
                request.Leverage,
                isolated: request.MarginMode == null ? null : request.MarginMode == SharedMarginMode.Isolated,
                ct: ct).ConfigureAwait(false);
            if (!result.Success)
                return HttpResult.Fail<SharedLeverage>(result);

            if (result.Data is decimal leverage)
                return HttpResult.Ok(result, new SharedLeverage(leverage) { MarginMode = request.MarginMode });

            return await GetLeverageAsync(new GetLeverageRequest(request.Symbol, marginMode: request.MarginMode), ct).ConfigureAwait(false);
        }

        #endregion
    }
}
