using Coinbase.Net.Enums;
using Coinbase.Net.Objects.Models;
using CryptoExchange.Net;
using CryptoExchange.Net.Objects;
using CryptoExchange.Net.SharedApis;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Coinbase.Net.Clients.GlobalDerivativesApi
{
    internal partial class CoinbaseRestClientGlobalDerivativesSharedApi
    {
        #region Get Futures Order Trades

        public GetFuturesOrderTradesOptions GetFuturesOrderTradesOptions { get; } = new GetFuturesOrderTradesOptions(_exchangeName, true)
        { ExchangeParameterRules = [ExchangeParameterRule.Optional("historical", "Select the historical trade index", true)] };

        async Task<IExchangeCallResult<SharedUserTrade[]>> IGetFuturesOrderTrades.GetFuturesOrderTradesAsync(GetOrderTradesRequest request, CancellationToken ct)
            => await GetFuturesOrderTradesAsync(request, ct).ConfigureAwait(false);

        public async Task<HttpResult<SharedUserTrade[]>> GetFuturesOrderTradesAsync(GetOrderTradesRequest request, CancellationToken ct)
        {
            var validationError = GetFuturesOrderTradesOptions.ValidateRequest(request, this);
            if (validationError != null)
                return HttpResult.Fail<SharedUserTrade[]>(Exchange, validationError);

            var result = await _api.Trading.GetUserTradesByOrderAsync(request.OrderId, historical: request.GetParamValue<bool?>(_exchangeName, "historical"), ct: ct).ConfigureAwait(false);
            if (!result.Success)
                return HttpResult.Fail<SharedUserTrade[]>(result);

            var symbol = request.Symbol!.GetSymbol(FormatSymbol);
            var trades = result.Data.Where(x => x.Symbol == symbol && x.Timestamp != null && x.Price != null);
            return HttpResult.Ok(result, trades.Select(x => MapUserTrade(request.Symbol, x)).ToArray());
        }

        #endregion

        #region Get Futures User Trade History

        public GetFuturesUserTradeHistoryOptions GetFuturesUserTradeHistoryOptions { get; } = new GetFuturesUserTradeHistoryOptions(_exchangeName, true, true, true, 1000)
        {
            ParameterRuleOverrides = [RequestParameterRuleOverride<GetUserTradesRequest>.Required(x => x.Symbol)],
            ExchangeParameterRules = [ExchangeParameterRule.Optional("historical", "Select the historical trade index", true)]
        };

        async Task<IExchangeCallResult<SharedUserTrade[]>> IGetFuturesUserTradeHistory.GetFuturesUserTradeHistoryAsync(GetUserTradesRequest request, PageRequest? pageRequest, CancellationToken ct)
            => await GetFuturesUserTradeHistoryAsync(request, pageRequest, ct).ConfigureAwait(false);

        public async Task<HttpResult<SharedUserTrade[]>> GetFuturesUserTradeHistoryAsync(GetUserTradesRequest request, PageRequest? pageRequest, CancellationToken ct)
        {
            var validationError = GetFuturesUserTradeHistoryOptions.ValidateRequest(request, this);
            if (validationError != null)
                return HttpResult.Fail<SharedUserTrade[]>(Exchange, validationError);

            var sharedSymbol = request.Symbol!;
            var ascending = request.Direction != DataDirection.Descending;
            long? sequence = long.TryParse(pageRequest?.FromId, NumberStyles.Integer, CultureInfo.InvariantCulture, out var from) ? from : null;
            var result = await _api.Trading.GetUserTradesAsync(
                sharedSymbol.GetSymbol(FormatSymbol),
                startSequenceNumber: ascending ? sequence : null,
                endSequenceNumber: ascending ? null : sequence,
                sorting: ascending ? CoinbaseDerivativesSortOrder.Ascending : CoinbaseDerivativesSortOrder.Descending,
                historical: request.GetParamValue<bool?>(_exchangeName, "historical"),
                startTime: ascending && sequence.HasValue ? null : request.StartTime,
                endTime: !ascending && sequence.HasValue ? null : request.EndTime,
                limit: request.Limit ?? 100,
                ct: ct).ConfigureAwait(false);
            if (!result.Success)
                return HttpResult.Fail<SharedUserTrade[]>(result);

            var trades = ExchangeHelpers.ApplyFilter(
                result.Data.Trades.Where(x => x.Timestamp != null && x.Price != null),
                x => x.Timestamp!.Value,
                request.StartTime,
                request.EndTime,
                ascending ? DataDirection.Ascending : DataDirection.Descending).ToArray();
            var next = result.Data.HasMore == true && trades.LastOrDefault()?.SequenceNumber != null
                ? Pagination.NextPageFromId((trades.Last().SequenceNumber!.Value + (ascending ? 1 : -1)).ToString(CultureInfo.InvariantCulture))
                : null;
            return HttpResult.Ok(result, trades.Select(x => MapUserTrade(sharedSymbol, x)).ToArray(), next);
        }

        #endregion

        internal static SharedUserTrade MapUserTrade(SharedSymbol? symbol, CoinbaseDerivativesUserTrade trade)
            => new SharedUserTrade(
                symbol,
                trade.Symbol,
                trade.OrderId ?? string.Empty,
                trade.TradeId ?? string.Empty,
                trade.Direction == null ? null : MapSide(trade.Direction),
                MapQuantity(trade.Quantity, trade.ContractQuantity),
                trade.Price!.Value,
                trade.Timestamp!.Value)
            {
                ClientOrderId = trade.Label,
                Fee = trade.Fee,
                FeeAsset = trade.FeeAsset,
                Role = trade.Liquidity == null ? null : trade.Liquidity == CoinbaseDerivativesTradeLiquidity.M ? SharedRole.Maker : SharedRole.Taker
            };
    }
}
