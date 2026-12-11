using Coinbase.Net.Enums;
using Coinbase.Net.Objects.Models;
using CryptoExchange.Net.Objects;
using CryptoExchange.Net.Objects.Sockets;
using CryptoExchange.Net.SharedApis;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Coinbase.Net.Clients.GlobalDerivativesApi
{
    internal partial class CoinbaseSocketClientGlobalDerivativesSharedApi
    {
        #region Get Order Book

        public GetOrderBookOptions GetOrderBookOptions { get; } = new GetOrderBookOptions(_exchangeName, new[] { 1, 5, 10, 20, 50, 100, 1000, 10000 }, false);

        async Task<IExchangeCallResult<SharedOrderBook>> IGetOrderBook.GetOrderBookAsync(GetOrderBookRequest request, CancellationToken ct)
            => await GetOrderBookAsync(request, ct).ConfigureAwait(false);

        public async Task<QueryResult<SharedOrderBook>> GetOrderBookAsync(GetOrderBookRequest request, CancellationToken ct)
        {
            var validationError = GetOrderBookOptions.ValidateRequest(request, this);
            if (validationError != null)
                return QueryResult.Fail<SharedOrderBook>(Exchange, validationError);

            var symbol = request.Symbol!.GetSymbol(FormatSymbol);

            var result = await _api.ExchangeData.GetOrderBookAsync(symbol, request.Limit.HasValue ? GetOrderBookOptions.DepthSupport.GetSupportedDepth(request.Limit.Value) : null, ct).ConfigureAwait(false);
            return result.Success ? QueryResult.Ok(result, new SharedOrderBook(SharedQuantityType.BaseAsset, result.Data.SequenceNumber, result.Data.Asks, result.Data.Bids)) : QueryResult.Fail<SharedOrderBook>(result);
        }

        #endregion

        #region Subscribe Order Book

        public SubscribeOrderBookOptions SubscribeOrderBookOptions { get; } = new SubscribeOrderBookOptions(_exchangeName, false, [1, 10, 20], false)
        {
            ParameterRuleOverrides = [RequestParameterRuleOverride<SubscribeOrderBookRequest>.Required(x => x.Symbol)]
        };

        public Task<WebSocketResult<UpdateSubscription>> SubscribeToOrderBookUpdatesAsync(
            SubscribeOrderBookRequest request,
            Action<DataEvent<SharedOrderBook>> handler,
            CancellationToken ct)
        {
            var validationError = SubscribeOrderBookOptions.ValidateRequest(request, this);
            if (validationError != null)
                return Task.FromResult(WebSocketResult.Fail<UpdateSubscription>(Exchange, validationError));

            var symbol = request.Symbol!;
            return _api.ExchangeData.SubscribeToGroupedOrderBookUpdatesAsync(
                symbol.GetSymbol(FormatSymbol),
                request.Limit ?? 20,
                update => handler(update.ToType(new SharedOrderBook(SharedQuantityType.BaseAsset, update.Data.SequenceNumber, update.Data.Asks, update.Data.Bids))),
                ct: ct);
        }

        #endregion

        #region Subscribe Incremental Order Book

        public SubscribeIncrementalOrderBookOptions SubscribeIncrementalOrderBookOptions { get; } = new SubscribeIncrementalOrderBookOptions(_exchangeName, false, [], true, SharedOrderBookSubscriptionType.SnapshotThenIncremental)
        {
            ParameterRuleOverrides = [RequestParameterRuleOverride<SubscribeOrderBookRequest>.Required(x => x.Symbol)]
        };

        public Task<WebSocketResult<UpdateSubscription>> SubscribeToIncrementalOrderBookUpdatesAsync(
            SubscribeOrderBookRequest request,
            Action<DataEvent<SharedIncrementalOrderBook>> handler,
            CancellationToken ct)
        {
            var validationError = SubscribeIncrementalOrderBookOptions.ValidateRequest(request, this);
            if (validationError != null)
                return Task.FromResult(WebSocketResult.Fail<UpdateSubscription>(Exchange, validationError));

            var symbol = request.Symbol!;
            return _api.ExchangeData.SubscribeToOrderBookUpdatesAsync(
                symbol.GetSymbol(FormatSymbol),
                update => handler(update.ToType(new SharedIncrementalOrderBook(
                    SharedQuantityType.BaseAsset,
                    update.Data.PreviousSequenceNumber + 1,
                    update.Data.SequenceNumber,
                    update.Data.Asks.Select(MapOrderBookChange).ToArray(),
                    update.Data.Bids.Select(MapOrderBookChange).ToArray()))),
                ct: ct);
        }

        private static CoinbaseDerivativesOrderBookChange MapOrderBookChange(CoinbaseDerivativesOrderBookChange change)
            => change.Action == CoinbaseDerivativesOrderBookAction.Delete && change.Quantity != 0 ? change with { Quantity = 0 } : change;

        #endregion
    }
}
