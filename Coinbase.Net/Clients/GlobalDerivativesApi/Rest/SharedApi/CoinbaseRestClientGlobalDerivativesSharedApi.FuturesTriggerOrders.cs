using Coinbase.Net.Enums;
using CryptoExchange.Net.Objects;
using CryptoExchange.Net.SharedApis;
using System.Threading;
using System.Threading.Tasks;

namespace Coinbase.Net.Clients.GlobalDerivativesApi
{
    internal partial class CoinbaseRestClientGlobalDerivativesSharedApi
    {
        #region Place Futures Trigger Order

        public PlaceFuturesTriggerOrderOptions PlaceFuturesTriggerOrderOptions { get; } = new PlaceFuturesTriggerOrderOptions(_exchangeName, false)
        { ParameterRuleOverrides = [RequestParameterRuleOverride<PlaceFuturesTriggerOrderRequest>.NotSupported(x => x.PositionMode), RequestParameterRuleOverride<PlaceFuturesTriggerOrderRequest>.NotSupported(x => x.MarginMode), RequestParameterRuleOverride<PlaceFuturesTriggerOrderRequest>.NotSupported(x => x.Leverage)] };

        async Task<IExchangeCallResult<SharedId>> IPlaceFuturesTriggerOrder.PlaceFuturesTriggerOrderAsync(PlaceFuturesTriggerOrderRequest request, CancellationToken ct)
            => await PlaceFuturesTriggerOrderAsync(request, ct).ConfigureAwait(false);

        public async Task<HttpResult<SharedId>> PlaceFuturesTriggerOrderAsync(PlaceFuturesTriggerOrderRequest request, CancellationToken ct)
        {
            var validationError = PlaceFuturesTriggerOrderOptions.ValidateRequest(request, this);
            if (validationError != null)
                return HttpResult.Fail<SharedId>(Exchange, validationError);

            var sharedSymbol = request.Symbol!;
            var side = (request.PositionSide == SharedPositionSide.Long) == (request.OrderDirection == SharedTriggerOrderDirection.Enter) ? SharedOrderSide.Buy : SharedOrderSide.Sell;
            var quantity = request.Quantity?.QuantityInBaseAsset;
            var contracts = quantity == null ? request.Quantity?.QuantityInContracts : null;
            if (quantity is not > 0 && contracts is not > 0)
                return HttpResult.Fail<SharedId>(Exchange, ArgumentError.Invalid(nameof(request.Quantity), "Supply a positive native order quantity"));

            var stop = (side == SharedOrderSide.Buy) == (request.PriceDirection == SharedTriggerPriceDirection.PriceAbove);
            var type = stop
                ? (request.OrderPrice == null ? CoinbaseDerivativesOrderType.StopMarket : CoinbaseDerivativesOrderType.StopLimit)
                : (request.OrderPrice == null ? CoinbaseDerivativesOrderType.TakeMarket : CoinbaseDerivativesOrderType.TakeLimit);
            var trigger = request.TriggerPriceType switch
            {
                SharedTriggerPriceType.MarkPrice => CoinbaseDerivativesTriggerPriceType.MarkPrice,
                SharedTriggerPriceType.IndexPrice => CoinbaseDerivativesTriggerPriceType.IndexPrice,
                _ => CoinbaseDerivativesTriggerPriceType.LastPrice
            };
            var result = await PlaceOrderAsync(
                sharedSymbol.GetSymbol(FormatSymbol),
                side,
                type,
                quantity,
                contracts,
                request.OrderPrice,
                request.ClientOrderId,
                request.TimeInForce,
                request.OrderPrice == null ? null : false,
                request.ReduceOnly ?? (request.OrderDirection == SharedTriggerOrderDirection.Exit),
                request.TriggerPrice,
                trigger,
                ct).ConfigureAwait(false);
            return MapOrderId(result);
        }

        #endregion

        #region Get Futures Trigger Order

        public GetFuturesTriggerOrderOptions GetFuturesTriggerOrderOptions { get; } = new GetFuturesTriggerOrderOptions(_exchangeName, true);

        async Task<IExchangeCallResult<SharedFuturesTriggerOrder>> IGetFuturesTriggerOrder.GetFuturesTriggerOrderAsync(GetOrderRequest request, CancellationToken ct)
            => await GetFuturesTriggerOrderAsync(request, ct).ConfigureAwait(false);

        public async Task<HttpResult<SharedFuturesTriggerOrder>> GetFuturesTriggerOrderAsync(GetOrderRequest request, CancellationToken ct)
        {
            var validationError = GetFuturesTriggerOrderOptions.ValidateRequest(request, this);
            if (validationError != null)
                return HttpResult.Fail<SharedFuturesTriggerOrder>(Exchange, validationError);

            var result = await _api.Trading.GetOrderAsync(request.OrderId, ct: ct).ConfigureAwait(false);
            if (!result.Success)
                return HttpResult.Fail<SharedFuturesTriggerOrder>(result);

            var order = result.Data;
            if (order.TriggerPrice == null || !IsTriggerOrder(order.OrderType) && order.TriggerOrderId == null)
                return HttpResult.Fail<SharedFuturesTriggerOrder>(result, ArgumentError.Invalid(nameof(request.OrderId), "The order is not a trigger order"));

            var symbol = request.Symbol ?? ParsePerpetualSymbol(order.Symbol);
            SharedPositionSide? positionSide = order.Direction == null || order.ReduceOnly == null
                ? null
                : (order.Direction == CoinbaseDerivativesOrderSide.Buy) != order.ReduceOnly.Value ? SharedPositionSide.Long : SharedPositionSide.Short;
            return HttpResult.Ok(
                result,
                new SharedFuturesTriggerOrder(
                    symbol,
                    order.Symbol,
                    order.TriggerOrderId ?? order.OrderId,
                    MapOrderType(order),
                    order.ReduceOnly == true ? SharedTriggerOrderDirection.Exit : null,
                    MapTriggerStatus(order.Status),
                    order.TriggerPrice.Value,
                    positionSide,
                    order.CreateTime)
                {
                    PlacedOrderId = order.TriggerOrderId == null ? null : order.OrderId,
                    OrderPrice = order.Price,
                    TimeInForce = MapTimeInForce(order.TimeInForce),
                    OrderQuantity = symbol == null ? null : MapQuantity(order.Quantity, order.ContractQuantity),
                    QuantityFilled = symbol == null ? null : MapQuantity(order.FilledQuantity),
                    AveragePrice = order.AveragePrice,
                    ClientOrderId = order.Label,
                    UpdateTime = order.UpdateTime
                });
        }

        #endregion

        #region Cancel Futures Trigger Order

        public CancelFuturesTriggerOrderOptions CancelFuturesTriggerOrderOptions { get; } = new CancelFuturesTriggerOrderOptions(_exchangeName, true);

        async Task<IExchangeCallResult<SharedId>> ICancelFuturesTriggerOrder.CancelFuturesTriggerOrderAsync(CancelOrderRequest request, CancellationToken ct)
            => await CancelFuturesTriggerOrderAsync(request, ct).ConfigureAwait(false);

        public async Task<HttpResult<SharedId>> CancelFuturesTriggerOrderAsync(CancelOrderRequest request, CancellationToken ct)
        {
            var validationError = CancelFuturesTriggerOrderOptions.ValidateRequest(request, this);
            if (validationError != null)
                return HttpResult.Fail<SharedId>(Exchange, validationError);

            var result = await _api.Trading.CancelOrderAsync(request.OrderId, ct: ct).ConfigureAwait(false);
            return result.Success ? HttpResult.Ok(result, new SharedId(result.Data.OrderId)) : HttpResult.Fail<SharedId>(result);
        }

        #endregion
    }
}
