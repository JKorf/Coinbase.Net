using Coinbase.Net.Enums;
using Coinbase.Net.Objects.Models;
using CryptoExchange.Net.Objects;
using CryptoExchange.Net.Objects.Sockets;
using CryptoExchange.Net.SharedApis;
using static Coinbase.Net.Clients.GlobalDerivativesApi.CoinbaseRestClientGlobalDerivativesSharedApi;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Coinbase.Net.Clients.GlobalDerivativesApi
{
    internal partial class CoinbaseSocketClientGlobalDerivativesSharedApi
    {
        #region Place Futures Order

        public SharedFeeDeductionType FuturesFeeDeductionType => SharedFeeDeductionType.AddToCost;
        public SharedFeeAssetType FuturesFeeAssetType => SharedFeeAssetType.Variable;
        public SharedOrderType[] FuturesSupportedOrderTypes { get; } = [SharedOrderType.Limit, SharedOrderType.LimitMaker, SharedOrderType.Market];
        public SharedTimeInForce[] FuturesSupportedTimeInForce { get; } = [SharedTimeInForce.GoodTillCanceled, SharedTimeInForce.ImmediateOrCancel, SharedTimeInForce.FillOrKill];
        public SharedQuantitySupport FuturesSupportedOrderQuantity { get; } = new SharedQuantitySupport(
            SharedQuantityType.BaseAsset,
            SharedQuantityType.BaseAsset,
            SharedQuantityType.BaseAsset,
            SharedQuantityType.BaseAsset);

        public PlaceFuturesOrderOptions PlaceFuturesOrderOptions { get; } = new PlaceFuturesOrderOptions(_exchangeName, false)
        { ParameterRuleOverrides = [RequestParameterRuleOverride<PlaceFuturesOrderRequest>.NotSupported(x => x.PositionSide), RequestParameterRuleOverride<PlaceFuturesOrderRequest>.NotSupported(x => x.MarginMode), RequestParameterRuleOverride<PlaceFuturesOrderRequest>.NotSupported(x => x.Leverage)] };

        async Task<IExchangeCallResult<SharedId>> IPlaceFuturesOrder.PlaceFuturesOrderAsync(PlaceFuturesOrderRequest request, CancellationToken ct)
            => await PlaceFuturesOrderAsync(request, ct).ConfigureAwait(false);

        public async Task<QueryResult<SharedId>> PlaceFuturesOrderAsync(PlaceFuturesOrderRequest request, CancellationToken ct)
        {
            var validationError = PlaceFuturesOrderOptions.ValidateRequest(request, this);
            if (validationError != null)
                return QueryResult.Fail<SharedId>(Exchange, validationError);

            var sharedSymbol = request.Symbol!;
            var symbol = sharedSymbol.GetSymbol(FormatSymbol);

            var quantity = request.Quantity?.QuantityInBaseAsset;
            if (quantity is not > 0)
                return QueryResult.Fail<SharedId>(Exchange, ArgumentError.Invalid(nameof(request.Quantity), "Supply a positive base asset quantity"));

            var postOnly = request.OrderType == SharedOrderType.LimitMaker;
            if (postOnly && request.TimeInForce is not (null or SharedTimeInForce.GoodTillCanceled))
                return QueryResult.Fail<SharedId>(Exchange, ArgumentError.Invalid(nameof(request.TimeInForce), "Post-only orders require good-till-canceled time in force"));
            var result = await PlaceOrderAsync(
                symbol,
                request.Side,
                request.OrderType == SharedOrderType.Market ? CoinbaseDerivativesOrderType.Market : CoinbaseDerivativesOrderType.Limit,
                quantity,
                null,
                request.Price,
                request.ClientOrderId,
                request.TimeInForce,
                request.OrderType == SharedOrderType.Market ? null : postOnly,
                request.ReduceOnly,
                null,
                null,
                ct).ConfigureAwait(false);
            return MapOrderId(result);
        }

        #endregion

        #region Edit Futures Order

        public EditFuturesOrderOptions EditFuturesOrderOptions { get; } = new EditFuturesOrderOptions(_exchangeName)
        { ParameterRuleOverrides = [RequestParameterRuleOverride<EditOrderRequest>.Required(x => x.Symbol)] };

        async Task<IExchangeCallResult<SharedId>> IEditFuturesOrder.EditFuturesOrderAsync(EditOrderRequest request, CancellationToken ct)
            => await EditFuturesOrderAsync(request, ct).ConfigureAwait(false);

        public async Task<QueryResult<SharedId>> EditFuturesOrderAsync(EditOrderRequest request, CancellationToken ct)
        {
            var validationError = EditFuturesOrderOptions.ValidateRequest(request, this);
            if (validationError != null)
                return QueryResult.Fail<SharedId>(Exchange, validationError);

            return await EditSharedOrderAsync(request, false, ct).ConfigureAwait(false);
        }

        #endregion

        #region Edit Futures Order By Client Order Id

        public EditFuturesOrderByClientOrderIdOptions EditFuturesOrderByClientOrderIdOptions { get; } = new EditFuturesOrderByClientOrderIdOptions(_exchangeName, true)
        { ParameterRuleOverrides = [RequestParameterRuleOverride<EditOrderRequest>.Required(x => x.Symbol)] };

        async Task<IExchangeCallResult<SharedId>> IEditFuturesOrderByClientOrderId.EditFuturesOrderByClientOrderIdAsync(EditOrderRequest request, CancellationToken ct)
            => await EditFuturesOrderByClientOrderIdAsync(request, ct).ConfigureAwait(false);

        public async Task<QueryResult<SharedId>> EditFuturesOrderByClientOrderIdAsync(EditOrderRequest request, CancellationToken ct)
        {
            var validationError = EditFuturesOrderByClientOrderIdOptions.ValidateRequest(request, this);
            if (validationError != null)
                return QueryResult.Fail<SharedId>(Exchange, validationError);

            return await EditSharedOrderAsync(request, true, ct).ConfigureAwait(false);
        }

        #endregion

        #region Cancel Futures Order

        public CancelFuturesOrderOptions CancelFuturesOrderOptions { get; } = new CancelFuturesOrderOptions(_exchangeName, true);

        async Task<IExchangeCallResult<SharedId>> ICancelFuturesOrder.CancelFuturesOrderAsync(CancelOrderRequest request, CancellationToken ct)
            => await CancelFuturesOrderAsync(request, ct).ConfigureAwait(false);

        public async Task<QueryResult<SharedId>> CancelFuturesOrderAsync(CancelOrderRequest request, CancellationToken ct)
        {
            var validationError = CancelFuturesOrderOptions.ValidateRequest(request, this);
            if (validationError != null)
                return QueryResult.Fail<SharedId>(Exchange, validationError);

            var result = await _api.Trading.CancelOrderAsync(request.OrderId, ct: ct).ConfigureAwait(false);
            return result.Success ? QueryResult.Ok(result, new SharedId(result.Data.OrderId)) : QueryResult.Fail<SharedId>(result);
        }

        #endregion

        #region Cancel Futures Order By Client Order Id

        public CancelFuturesOrderByClientOrderIdOptions CancelFuturesOrderByClientOrderIdOptions { get; } = new CancelFuturesOrderByClientOrderIdOptions(_exchangeName, true);

        async Task<IExchangeCallResult<SharedId>> ICancelFuturesOrderByClientOrderId.CancelFuturesOrderByClientOrderIdAsync(CancelOrderRequest request, CancellationToken ct)
            => await CancelFuturesOrderByClientOrderIdAsync(request, ct).ConfigureAwait(false);

        public async Task<QueryResult<SharedId>> CancelFuturesOrderByClientOrderIdAsync(CancelOrderRequest request, CancellationToken ct)
        {
            var validationError = CancelFuturesOrderByClientOrderIdOptions.ValidateRequest(request, this);
            if (validationError != null)
                return QueryResult.Fail<SharedId>(Exchange, validationError);

            var existing = await GetOrderByLabelAsync(request.Symbol!, request.OrderId, ct).ConfigureAwait(false);
            if (!existing.Success)
                return QueryResult.Fail<SharedId>(existing);

            var result = await _api.Trading.CancelOrderAsync(existing.Data.OrderId, ct: ct).ConfigureAwait(false);
            return result.Success ? QueryResult.Ok(result, new SharedId(result.Data.OrderId)) : QueryResult.Fail<SharedId>(result);
        }

        #endregion

        #region Cancel All Futures Orders

        public CancelAllFuturesOrdersOptions CancelAllFuturesOrdersOptions { get; } = new CancelAllFuturesOrdersOptions(_exchangeName);

        async Task<IExchangeCallResult> ICancelAllFuturesOrders.CancelAllFuturesOrdersAsync(CancelAllOrdersRequest request, CancellationToken ct)
            => await CancelAllFuturesOrdersAsync(request, ct).ConfigureAwait(false);

        public async Task<QueryResult> CancelAllFuturesOrdersAsync(CancelAllOrdersRequest request, CancellationToken ct)
        {
            var validationError = CancelAllFuturesOrdersOptions.ValidateRequest(request, this);
            if (validationError != null)
                return QueryResult.Fail(Exchange, validationError);

            var orders = await _api.Trading.GetOpenOrdersAsync(kind: CoinbaseDerivativesSymbolKind.Future, ct: ct).ConfigureAwait(false);
            if (!orders.Success)
                return orders;

            foreach (var symbol in orders.Data.Select(x => x.Symbol).Distinct().Where(x => ParsePerpetualSymbol(x) != null))
            {
                var result = await _api.Trading.CancelAllOrdersBySymbolAsync(symbol, ct: ct).ConfigureAwait(false);
                if (!result.Success)
                    return result;
            }

            return orders;
        }

        #endregion

        #region Cancel All Futures Symbol Orders

        public CancelAllFuturesSymbolOrdersOptions CancelAllFuturesSymbolOrdersOptions { get; } = new CancelAllFuturesSymbolOrdersOptions(_exchangeName, true);

        async Task<IExchangeCallResult> ICancelAllFuturesSymbolOrders.CancelAllFuturesSymbolOrdersAsync(CancelAllSymbolOrdersRequest request, CancellationToken ct)
            => await CancelAllFuturesSymbolOrdersAsync(request, ct).ConfigureAwait(false);

        public async Task<QueryResult<SharedId>> CancelAllFuturesSymbolOrdersAsync(CancelAllSymbolOrdersRequest request, CancellationToken ct)
        {
            var validationError = CancelAllFuturesSymbolOrdersOptions.ValidateRequest(request, this);
            if (validationError != null)
                return QueryResult.Fail<SharedId>(Exchange, validationError);

            var result = await _api.Trading.CancelAllOrdersBySymbolAsync(request.Symbol!.GetSymbol(FormatSymbol), ct: ct).ConfigureAwait(false);
            return result.Success ? QueryResult.Ok(result, new SharedId(null)) : QueryResult.Fail<SharedId>(result);
        }

        #endregion

        #region Subscribe Futures Orders

        public SubscribeFuturesOrderOptions SubscribeFuturesOrderOptions { get; } = new SubscribeFuturesOrderOptions(_exchangeName, true);

        public Task<WebSocketResult<UpdateSubscription>> SubscribeToFuturesOrderUpdatesAsync(
            SubscribeFuturesOrderRequest request,
            Action<DataEvent<SharedFuturesOrderUpdate[]>> handler,
            CancellationToken ct)
        {
            var validationError = SubscribeFuturesOrderOptions.ValidateRequest(request, this);
            if (validationError != null)
                return Task.FromResult(WebSocketResult.Fail<UpdateSubscription>(Exchange, validationError));

            return _api.Trading.SubscribeToUserChangesUpdatesByAssetAsync(
                CoinbaseDerivativesSymbolKind.Future,
                "any",
                update =>
                {
                    var orders = update.Data.Orders.Select(order => (Order: order, Symbol: ParsePerpetualSymbol(order.Symbol)))
                        .Where(x => x.Symbol != null)
                        .Select(x => MapFuturesOrderUpdate(x.Symbol, x.Order)).ToArray();
                    if (orders.Length > 0)
                        handler(update.ToType(orders));
                },
                ct: ct);
        }

        #endregion

        private static SharedFuturesOrderUpdate MapFuturesOrderUpdate(SharedSymbol? symbol, CoinbaseDerivativesOrder order)
            => new SharedFuturesOrderUpdate(symbol, order.Symbol, order.OrderId, MapOrderType(order), MapSide(order.Direction), MapOrderStatus(order.Status), order.CreateTime)
            {
                ClientOrderId = string.IsNullOrEmpty(order.Label) ? null : order.Label,
                OrderPrice = order.Price,
                AveragePrice = order.AveragePrice,
                OrderQuantity = symbol == null ? null : MapQuantity(order.Quantity, order.ContractQuantity),
                QuantityFilled = symbol == null ? null : MapQuantity(order.FilledQuantity),
                UpdateTime = order.UpdateTime,
                TimeInForce = MapTimeInForce(order.TimeInForce),
                TriggerPrice = order.TriggerPrice,
                ReduceOnly = order.ReduceOnly,
                IsTriggerOrder = IsTriggerOrder(order.OrderType) || order.TriggerOrderId != null
            };
    }
}
