using Coinbase.Net.Enums;
using Coinbase.Net.Objects.Models;
using CryptoExchange.Net.Objects;
using CryptoExchange.Net.SharedApis;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Coinbase.Net.Clients.GlobalDerivativesApi
{
    internal partial class CoinbaseRestClientGlobalDerivativesSharedApi
    {
        #region Get Positions

        public GetPositionsOptions GetPositionsOptions { get; } = new GetPositionsOptions(_exchangeName, true);

        async Task<IExchangeCallResult<SharedPosition[]>> IGetPositions.GetPositionsAsync(GetPositionsRequest request, CancellationToken ct)
            => await GetPositionsAsync(request, ct).ConfigureAwait(false);

        public async Task<HttpResult<SharedPosition[]>> GetPositionsAsync(GetPositionsRequest request, CancellationToken ct)
        {
            var validationError = GetPositionsOptions.ValidateRequest(request, this);
            if (validationError != null)
                return HttpResult.Fail<SharedPosition[]>(Exchange, validationError);

            var symbol = request.Symbol?.GetSymbol(FormatSymbol);
            var result = await _api.Trading.GetPositionsAsync(kind: CoinbaseDerivativesInstrumentKind.Future, ct: ct).ConfigureAwait(false);
            if (!result.Success)
                return HttpResult.Fail<SharedPosition[]>(result);

            var positions = result.Data
                .Where(x => x.Direction != CoinbaseDerivativesPositionDirection.None && (symbol == null || x.Symbol == symbol))
                .Select(x => (Position: x, Symbol: ParsePerpetualSymbol(x.Symbol)))
                .Where(x => x.Symbol != null)
                .Select(x => MapPosition(x.Symbol!, x.Position)).ToArray();

            return HttpResult.Ok(result, positions);
        }

        #endregion

        internal static SharedPosition MapPosition(SharedSymbol symbol, CoinbaseDerivativesPosition position)
            => new SharedPosition(symbol, position.Symbol, new SharedOrderQuantity(Math.Abs(position.Quantity)), null)
            {
                UnrealizedPnl = position.UnrealizedPnl,
                LiquidationPrice = position.EstimatedLiquidationPrice,
                Leverage = position.Leverage,
                AverageOpenPrice = position.AveragePrice,
                PositionMode = SharedPositionMode.OneWay,
                PositionSide = position.Direction == CoinbaseDerivativesPositionDirection.Short ? SharedPositionSide.Short : SharedPositionSide.Long
            };

        #region Close Full Position

        public CloseFullPositionOptions CloseFullPositionOptions { get; } = new CloseFullPositionOptions(_exchangeName, true)
        { ParameterRuleOverrides = [RequestParameterRuleOverride<CloseFullPositionRequest>.NotSupported(x => x.MarginMode), RequestParameterRuleOverride<CloseFullPositionRequest>.NotSupported(x => x.PositionSide)] };

        async Task<IExchangeCallResult<SharedId>> ICloseFullPosition.CloseFullPositionAsync(CloseFullPositionRequest request, CancellationToken ct)
            => await CloseFullPositionAsync(request, ct).ConfigureAwait(false);

        public async Task<HttpResult<SharedId>> CloseFullPositionAsync(CloseFullPositionRequest request, CancellationToken ct)
        {
            var validationError = CloseFullPositionOptions.ValidateRequest(request, this);
            if (validationError != null)
                return HttpResult.Fail<SharedId>(Exchange, validationError);

            var result = await _api.Trading.ClosePositionAsync(request.Symbol!.GetSymbol(FormatSymbol), CoinbaseDerivativesClosePositionOrderType.Market, ct: ct).ConfigureAwait(false);
            return MapOrderId(result);
        }

        #endregion
    }
}
