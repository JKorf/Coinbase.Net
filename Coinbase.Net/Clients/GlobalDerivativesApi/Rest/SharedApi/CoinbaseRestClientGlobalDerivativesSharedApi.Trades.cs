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
        #region Get Recent Trades

        public GetRecentTradesOptions GetRecentTradesOptions { get; } = new GetRecentTradesOptions(_exchangeName, 1000, false);

        async Task<IExchangeCallResult<SharedTrade[]>> IGetRecentTrades.GetRecentTradesAsync(GetRecentTradesRequest request, CancellationToken ct)
            => await GetRecentTradesAsync(request, ct).ConfigureAwait(false);

        public async Task<HttpResult<SharedTrade[]>> GetRecentTradesAsync(GetRecentTradesRequest request, CancellationToken ct)
        {
            var validationError = GetRecentTradesOptions.ValidateRequest(request, this);
            if (validationError != null)
                return HttpResult.Fail<SharedTrade[]>(Exchange, validationError);

            var symbol = request.Symbol!.GetSymbol(FormatSymbol);

            var result = await _api.ExchangeData.GetTradesAsync(symbol, sorting: CoinbaseDerivativesSortOrder.Descending, limit: request.Limit, ct: ct).ConfigureAwait(false);
            return result.Success ? HttpResult.Ok(result, result.Data.Trades.Where(x => x.Timestamp != null && x.Price != null).Select(trade => MapTrade(request.Symbol!, trade)).ToArray()) : HttpResult.Fail<SharedTrade[]>(result);
        }

        #endregion

        #region Get Trade History

        public GetTradeHistoryOptions GetTradeHistoryOptions { get; } = new GetTradeHistoryOptions(_exchangeName, true, true, true, 1000, false);

        async Task<IExchangeCallResult<SharedTrade[]>> IGetTradeHistory.GetTradeHistoryAsync(GetTradeHistoryRequest request, PageRequest? pageRequest, CancellationToken ct)
            => await GetTradeHistoryAsync(request, pageRequest, ct).ConfigureAwait(false);

        public async Task<HttpResult<SharedTrade[]>> GetTradeHistoryAsync(GetTradeHistoryRequest request, PageRequest? pageRequest, CancellationToken ct)
        {
            var validationError = GetTradeHistoryOptions.ValidateRequest(request, this);
            if (validationError != null)
                return HttpResult.Fail<SharedTrade[]>(Exchange, validationError);

            var sharedSymbol = request.Symbol!;
            var symbol = sharedSymbol.GetSymbol(FormatSymbol);
            var ascending = request.Direction != DataDirection.Descending;
            var limit = request.Limit ?? 1000;
            long? sequence = long.TryParse(pageRequest?.FromId, NumberStyles.Integer, CultureInfo.InvariantCulture, out var from) ? from : null;
            var result = await _api.ExchangeData.GetTradesAsync(
                symbol,
                startSequenceNumber: ascending ? sequence : null,
                endSequenceNumber: ascending ? null : sequence,
                startTime: ascending && sequence.HasValue ? null : request.StartTime,
                endTime: !ascending && sequence.HasValue ? null : request.EndTime,
                sorting: ascending ? CoinbaseDerivativesSortOrder.Ascending : CoinbaseDerivativesSortOrder.Descending,
                limit: limit,
                ct: ct).ConfigureAwait(false);
            if (!result.Success)
                return HttpResult.Fail<SharedTrade[]>(result);

            var trades = ExchangeHelpers.ApplyFilter(
                result.Data.Trades.Where(x => x.Timestamp != null && x.Price != null),
                x => x.Timestamp!.Value,
                request.StartTime,
                request.EndTime,
                ascending ? DataDirection.Ascending : DataDirection.Descending).ToArray();
            var next = result.Data.HasMore == true && trades.LastOrDefault()?.SequenceNumber != null
                ? Pagination.NextPageFromId((trades.Last().SequenceNumber!.Value + (ascending ? 1 : -1)).ToString(CultureInfo.InvariantCulture))
                : null;
            return HttpResult.Ok(result, trades.Select(trade => MapTrade(sharedSymbol, trade)).ToArray(), next);
        }

        #endregion

        internal static SharedTrade MapTrade(SharedSymbol symbol, CoinbaseDerivativesPublicTrade trade)
            => new SharedTrade(symbol, trade.Symbol, MapQuantity(trade.Quantity, trade.ContractQuantity), trade.Price!.Value, trade.Timestamp!.Value)
            {
                Side = trade.Direction == null ? null : MapSide(trade.Direction)
            };
    }
}
