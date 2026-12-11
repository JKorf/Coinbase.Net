using Coinbase.Net.Enums;
using Coinbase.Net.Objects.Models;
using CryptoExchange.Net.Objects;
using CryptoExchange.Net.SharedApis;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Coinbase.Net.Clients.GlobalDerivativesApi
{
    internal partial class CoinbaseRestClientGlobalDerivativesSharedApi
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

        public async Task<HttpResult<SharedId>> PlaceFuturesOrderAsync(PlaceFuturesOrderRequest request, CancellationToken ct)
        {
            var validationError = PlaceFuturesOrderOptions.ValidateRequest(request, this);
            if (validationError != null)
                return HttpResult.Fail<SharedId>(Exchange, validationError);

            var sharedSymbol = request.Symbol!;
            var symbol = sharedSymbol.GetSymbol(FormatSymbol);

            var quantity = request.Quantity?.QuantityInBaseAsset;
            if (quantity is not > 0)
                return HttpResult.Fail<SharedId>(Exchange, ArgumentError.Invalid(nameof(request.Quantity), "Supply a positive base asset quantity"));

            var postOnly = request.OrderType == SharedOrderType.LimitMaker;
            if (postOnly && request.TimeInForce is not (null or SharedTimeInForce.GoodTillCanceled))
                return HttpResult.Fail<SharedId>(Exchange, ArgumentError.Invalid(nameof(request.TimeInForce), "Post-only orders require good-till-canceled time in force"));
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

        #region Get Futures Order

        public GetFuturesOrderOptions GetFuturesOrderOptions { get; } = new GetFuturesOrderOptions(_exchangeName, true);

        async Task<IExchangeCallResult<SharedFuturesOrder>> IGetFuturesOrder.GetFuturesOrderAsync(GetOrderRequest request, CancellationToken ct)
            => await GetFuturesOrderAsync(request, ct).ConfigureAwait(false);

        public async Task<HttpResult<SharedFuturesOrder>> GetFuturesOrderAsync(GetOrderRequest request, CancellationToken ct)
        {
            var validationError = GetFuturesOrderOptions.ValidateRequest(request, this);
            if (validationError != null)
                return HttpResult.Fail<SharedFuturesOrder>(Exchange, validationError);

            var result = await _api.Trading.GetOrderAsync(request.OrderId, ct: ct).ConfigureAwait(false);
            return result.Success ? HttpResult.Ok(result, MapFuturesOrder(request.Symbol ?? ParsePerpetualSymbol(result.Data.Symbol), result.Data)) : HttpResult.Fail<SharedFuturesOrder>(result);
        }

        #endregion

        #region Get Futures Order By Client Order Id

        public GetFuturesOrderByClientOrderIdOptions GetFuturesOrderByClientOrderIdOptions { get; } = new GetFuturesOrderByClientOrderIdOptions(_exchangeName, true);

        async Task<IExchangeCallResult<SharedFuturesOrder>> IGetFuturesOrderByClientOrderId.GetFuturesOrderByClientOrderIdAsync(GetOrderRequest request, CancellationToken ct)
            => await GetFuturesOrderByClientOrderIdAsync(request, ct).ConfigureAwait(false);

        public async Task<HttpResult<SharedFuturesOrder>> GetFuturesOrderByClientOrderIdAsync(GetOrderRequest request, CancellationToken ct)
        {
            var validationError = GetFuturesOrderByClientOrderIdOptions.ValidateRequest(request, this);
            if (validationError != null)
                return HttpResult.Fail<SharedFuturesOrder>(Exchange, validationError);

            var result = await GetOrderByLabelAsync(request.Symbol!, request.OrderId, ct).ConfigureAwait(false);
            return result.Success ? HttpResult.Ok(result, MapFuturesOrder(request.Symbol, result.Data)) : HttpResult.Fail<SharedFuturesOrder>(result);
        }

        #endregion

        #region Edit Futures Order

        public EditFuturesOrderOptions EditFuturesOrderOptions { get; } = new EditFuturesOrderOptions(_exchangeName)
        { ParameterRuleOverrides = [RequestParameterRuleOverride<EditOrderRequest>.Required(x => x.Symbol)] };

        async Task<IExchangeCallResult<SharedId>> IEditFuturesOrder.EditFuturesOrderAsync(EditOrderRequest request, CancellationToken ct)
            => await EditFuturesOrderAsync(request, ct).ConfigureAwait(false);

        public async Task<HttpResult<SharedId>> EditFuturesOrderAsync(EditOrderRequest request, CancellationToken ct)
        {
            var validationError = EditFuturesOrderOptions.ValidateRequest(request, this);
            if (validationError != null)
                return HttpResult.Fail<SharedId>(Exchange, validationError);

            return await EditSharedOrderAsync(request, false, ct).ConfigureAwait(false);
        }

        #endregion

        #region Edit Futures Order By Client Order Id

        public EditFuturesOrderByClientOrderIdOptions EditFuturesOrderByClientOrderIdOptions { get; } = new EditFuturesOrderByClientOrderIdOptions(_exchangeName, true)
        { ParameterRuleOverrides = [RequestParameterRuleOverride<EditOrderRequest>.Required(x => x.Symbol)] };

        async Task<IExchangeCallResult<SharedId>> IEditFuturesOrderByClientOrderId.EditFuturesOrderByClientOrderIdAsync(EditOrderRequest request, CancellationToken ct)
            => await EditFuturesOrderByClientOrderIdAsync(request, ct).ConfigureAwait(false);

        public async Task<HttpResult<SharedId>> EditFuturesOrderByClientOrderIdAsync(EditOrderRequest request, CancellationToken ct)
        {
            var validationError = EditFuturesOrderByClientOrderIdOptions.ValidateRequest(request, this);
            if (validationError != null)
                return HttpResult.Fail<SharedId>(Exchange, validationError);

            return await EditSharedOrderAsync(request, true, ct).ConfigureAwait(false);
        }

        #endregion

        #region Cancel Futures Order

        public CancelFuturesOrderOptions CancelFuturesOrderOptions { get; } = new CancelFuturesOrderOptions(_exchangeName, true);

        async Task<IExchangeCallResult<SharedId>> ICancelFuturesOrder.CancelFuturesOrderAsync(CancelOrderRequest request, CancellationToken ct)
            => await CancelFuturesOrderAsync(request, ct).ConfigureAwait(false);

        public async Task<HttpResult<SharedId>> CancelFuturesOrderAsync(CancelOrderRequest request, CancellationToken ct)
        {
            var validationError = CancelFuturesOrderOptions.ValidateRequest(request, this);
            if (validationError != null)
                return HttpResult.Fail<SharedId>(Exchange, validationError);

            var result = await _api.Trading.CancelOrderAsync(request.OrderId, ct: ct).ConfigureAwait(false);
            return result.Success ? HttpResult.Ok(result, new SharedId(result.Data.OrderId)) : HttpResult.Fail<SharedId>(result);
        }

        #endregion

        #region Cancel Futures Order By Client Order Id

        public CancelFuturesOrderByClientOrderIdOptions CancelFuturesOrderByClientOrderIdOptions { get; } = new CancelFuturesOrderByClientOrderIdOptions(_exchangeName, true);

        async Task<IExchangeCallResult<SharedId>> ICancelFuturesOrderByClientOrderId.CancelFuturesOrderByClientOrderIdAsync(CancelOrderRequest request, CancellationToken ct)
            => await CancelFuturesOrderByClientOrderIdAsync(request, ct).ConfigureAwait(false);

        public async Task<HttpResult<SharedId>> CancelFuturesOrderByClientOrderIdAsync(CancelOrderRequest request, CancellationToken ct)
        {
            var validationError = CancelFuturesOrderByClientOrderIdOptions.ValidateRequest(request, this);
            if (validationError != null)
                return HttpResult.Fail<SharedId>(Exchange, validationError);

            var existing = await GetOrderByLabelAsync(request.Symbol!, request.OrderId, ct).ConfigureAwait(false);
            if (!existing.Success)
                return HttpResult.Fail<SharedId>(existing);

            var result = await _api.Trading.CancelOrderAsync(existing.Data.OrderId, ct: ct).ConfigureAwait(false);
            return result.Success ? HttpResult.Ok(result, new SharedId(result.Data.OrderId)) : HttpResult.Fail<SharedId>(result);
        }

        #endregion

        #region Cancel All Futures Orders

        public CancelAllFuturesOrdersOptions CancelAllFuturesOrdersOptions { get; } = new CancelAllFuturesOrdersOptions(_exchangeName);

        async Task<IExchangeCallResult> ICancelAllFuturesOrders.CancelAllFuturesOrdersAsync(CancelAllOrdersRequest request, CancellationToken ct)
            => await CancelAllFuturesOrdersAsync(request, ct).ConfigureAwait(false);

        public async Task<HttpResult> CancelAllFuturesOrdersAsync(CancelAllOrdersRequest request, CancellationToken ct)
        {
            var validationError = CancelAllFuturesOrdersOptions.ValidateRequest(request, this);
            if (validationError != null)
                return HttpResult.Fail(Exchange, validationError);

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

        public async Task<HttpResult> CancelAllFuturesSymbolOrdersAsync(CancelAllSymbolOrdersRequest request, CancellationToken ct)
        {
            var validationError = CancelAllFuturesSymbolOrdersOptions.ValidateRequest(request, this);
            if (validationError != null)
                return HttpResult.Fail(Exchange, validationError);

            return await _api.Trading.CancelAllOrdersBySymbolAsync(request.Symbol!.GetSymbol(FormatSymbol), ct: ct).ConfigureAwait(false);
        }

        #endregion

        #region Get Open Futures Orders

        public GetOpenFuturesOrdersOptions GetOpenFuturesOrdersOptions { get; } = new GetOpenFuturesOrdersOptions(_exchangeName, true);

        async Task<IExchangeCallResult<SharedFuturesOrder[]>> IGetOpenFuturesOrders.GetOpenFuturesOrdersAsync(GetOpenOrdersRequest request, CancellationToken ct)
            => await GetOpenFuturesOrdersAsync(request, ct).ConfigureAwait(false);

        public async Task<HttpResult<SharedFuturesOrder[]>> GetOpenFuturesOrdersAsync(GetOpenOrdersRequest request, CancellationToken ct)
        {
            var validationError = GetOpenFuturesOrdersOptions.ValidateRequest(request, this);
            if (validationError != null)
                return HttpResult.Fail<SharedFuturesOrder[]>(Exchange, validationError);

            var symbol = request.Symbol?.GetSymbol(FormatSymbol);
            var result = symbol == null
                ? await _api.Trading.GetOpenOrdersAsync(kind: CoinbaseDerivativesSymbolKind.Future, ct: ct).ConfigureAwait(false)
                : await _api.Trading.GetOpenOrdersBySymbolAsync(symbol, ct: ct).ConfigureAwait(false);
            if (!result.Success)
                return HttpResult.Fail<SharedFuturesOrder[]>(result);

            var orders = result.Data.Select(x => (Order: x, Symbol: request.Symbol ?? ParsePerpetualSymbol(x.Symbol)))
                .Where(x => x.Symbol != null)
                .Select(x => MapFuturesOrder(x.Symbol, x.Order)).ToArray();
            return HttpResult.Ok(result, orders);
        }

        #endregion

        #region Get Closed Futures Orders

        public GetFuturesClosedOrdersOptions GetClosedFuturesOrdersOptions { get; } = new GetFuturesClosedOrdersOptions(_exchangeName, false, true, false, 1000)
        { ExchangeParameterRules = [ExchangeParameterRule.Optional("historical", "Select the historical order index", true)] };

        async Task<IExchangeCallResult<SharedFuturesOrder[]>> IGetClosedFuturesOrders.GetClosedFuturesOrdersAsync(GetClosedOrdersRequest request, PageRequest? pageRequest, CancellationToken ct)
            => await GetClosedFuturesOrdersAsync(request, pageRequest, ct).ConfigureAwait(false);

        public async Task<HttpResult<SharedFuturesOrder[]>> GetClosedFuturesOrdersAsync(GetClosedOrdersRequest request, PageRequest? pageRequest, CancellationToken ct)
        {
            var validationError = GetClosedFuturesOrdersOptions.ValidateRequest(request, this);
            if (validationError != null)
                return HttpResult.Fail<SharedFuturesOrder[]>(Exchange, validationError);

            var sharedSymbol = request.Symbol!;
            var symbol = sharedSymbol.GetSymbol(FormatSymbol);
            var result = await _api.Trading.GetOrderHistoryAsync(
                symbol,
                includeOld: true,
                includeUnfilled: true,
                withContinuation: true,
                historical: request.GetParamValue<bool?>(_exchangeName, "historical"),
                continuation: pageRequest?.Cursor,
                limit: request.Limit ?? 100,
                ct: ct).ConfigureAwait(false);
            if (!result.Success)
                return HttpResult.Fail<SharedFuturesOrder[]>(result);

            var next = string.IsNullOrEmpty(result.Data.Continuation) ? null : new PageRequest { Cursor = result.Data.Continuation };
            var orders = result.Data.Orders.Where(x => MapOrderStatus(x.Status) is SharedOrderStatus.Filled or SharedOrderStatus.Canceled);
            return HttpResult.Ok(result, orders.Select(x => MapFuturesOrder(sharedSymbol, x)).ToArray(), next);
        }

        #endregion

        private static SharedFuturesOrder MapFuturesOrder(SharedSymbol? symbol, CoinbaseDerivativesOrder order)
            => new SharedFuturesOrder(symbol, order.Symbol, order.OrderId, MapOrderType(order), MapSide(order.Direction), MapOrderStatus(order.Status), order.CreateTime)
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
