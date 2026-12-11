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

        private HttpResult<SharedId> MapOrderId(HttpResult<CoinbaseDerivativesOrderResult> result)
        {
            if (!result.Success)
                return HttpResult.Fail<SharedId>(result);

            return result.Data.Order == null
                ? HttpResult.Fail<SharedId>(result, new DeserializeError("Coinbase did not return an order"))
                : HttpResult.Ok(result, new SharedId(result.Data.Order.OrderId));
        }

        private async Task<HttpResult<CoinbaseDerivativesOrder>> GetOrderByLabelAsync(SharedSymbol symbol, string label, CancellationToken ct)
        {
            var asset = symbol.QuoteAsset;
            var result = await _api.Trading.GetOrdersByLabelAsync(CoinbaseExchange.AssetAliases.CommonToExchangeName(asset.ToUpperInvariant()), label, ct: ct).ConfigureAwait(false);
            if (!result.Success)
                return HttpResult.Fail<CoinbaseDerivativesOrder>(result);

            var name = symbol.GetSymbol(FormatSymbol);
            var orders = result.Data.Where(order => order.Symbol == name && order.Label == label).Take(2).ToArray();
            if (orders.Length != 1)
                return HttpResult.Fail<CoinbaseDerivativesOrder>(result, ArgumentError.Invalid(nameof(label), "The label must identify exactly one order on the requested symbol"));

            return HttpResult.Ok(result, orders[0]);
        }

        public string GenerateClientOrderId() => Guid.NewGuid().ToString("N");

        private async Task<HttpResult<SharedId>> EditSharedOrderAsync(EditOrderRequest request, bool byLabel, CancellationToken ct)
        {
            var quantity = request.Quantity?.QuantityInBaseAsset;
            var contracts = quantity == null ? request.Quantity?.QuantityInContracts : null;
            if (request.Quantity != null && quantity is not > 0 && contracts is not > 0)
                return HttpResult.Fail<SharedId>(Exchange, ArgumentError.Invalid(nameof(request.Quantity), "Supply a positive native order quantity"));

            var orderId = request.OrderId;
            if (byLabel || request.Quantity == null)
            {
                var existing = byLabel
                    ? await GetOrderByLabelAsync(request.Symbol!, orderId, ct).ConfigureAwait(false)
                    : await _api.Trading.GetOrderAsync(orderId, ct: ct).ConfigureAwait(false);
                if (!existing.Success)
                    return HttpResult.Fail<SharedId>(existing);

                orderId = existing.Data.OrderId;
                if (request.Quantity == null)
                {
                    quantity = existing.Data.Quantity;
                    contracts = quantity == null ? existing.Data.ContractQuantity : null;
                }
            }

            var result = await _api.Trading.EditOrderAsync(orderId, quantity, contracts, request.Price, ct: ct).ConfigureAwait(false);
            return MapOrderId(result);
        }

        private static SharedTriggerOrderStatus MapTriggerStatus(CoinbaseDerivativesOrderStatus? status)
            => status switch
            {
                CoinbaseDerivativesOrderStatus.Open or CoinbaseDerivativesOrderStatus.Untriggered => SharedTriggerOrderStatus.Active,
                CoinbaseDerivativesOrderStatus.Filled => SharedTriggerOrderStatus.Filled,
                CoinbaseDerivativesOrderStatus.Triggered => SharedTriggerOrderStatus.Triggered,
                CoinbaseDerivativesOrderStatus.Cancelled or CoinbaseDerivativesOrderStatus.Rejected => SharedTriggerOrderStatus.CanceledOrRejected,
                _ => SharedTriggerOrderStatus.Unknown
            };
        private Task<HttpResult<CoinbaseDerivativesOrderResult>> PlaceOrderAsync(
            string symbol,
            SharedOrderSide side,
            CoinbaseDerivativesOrderType orderType,
            decimal? quantity,
            decimal? contracts,
            decimal? price,
            string? label,
            SharedTimeInForce? timeInForce,
            bool? postOnly,
            bool? reduceOnly,
            decimal? triggerPrice,
            CoinbaseDerivativesTriggerPriceType? trigger,
            CancellationToken ct)
        {
            return side == SharedOrderSide.Buy
                ? _api.Trading.PlaceBuyOrderAsync(
                    symbol,
                    quantity,
                    contracts,
                    orderType,
                    label,
                    price,
                    MapTimeInForce(timeInForce),
                    postOnly: postOnly,
                    rejectPostOnly: postOnly == true ? true : null,
                    reduceOnly: reduceOnly,
                    triggerPrice: triggerPrice,
                    trigger: trigger,
                    ct: ct)
                : _api.Trading.PlaceSellOrderAsync(
                    symbol,
                    quantity,
                    contracts,
                    orderType,
                    label,
                    price,
                    MapTimeInForce(timeInForce),
                    postOnly: postOnly,
                    rejectPostOnly: postOnly == true ? true : null,
                    reduceOnly: reduceOnly,
                    triggerPrice: triggerPrice,
                    trigger: trigger,
                    ct: ct);
        }

        internal static bool IsTriggerOrder(CoinbaseDerivativesOrderType? type)
            => type is CoinbaseDerivativesOrderType.StopLimit or CoinbaseDerivativesOrderType.StopMarket or CoinbaseDerivativesOrderType.TakeLimit or CoinbaseDerivativesOrderType.TakeMarket or CoinbaseDerivativesOrderType.TrailingStop;

        internal static SharedOrderType MapOrderType(CoinbaseDerivativesOrder order)
        {
            if (order.OriginalOrderType != null)
                return SharedOrderType.Market;

            return order.OrderType switch
            {
                CoinbaseDerivativesOrderType.Limit or CoinbaseDerivativesOrderType.StopLimit or CoinbaseDerivativesOrderType.TakeLimit => order.PostOnly == true ? SharedOrderType.LimitMaker : SharedOrderType.Limit,
                CoinbaseDerivativesOrderType.Market or CoinbaseDerivativesOrderType.MarketLimit or CoinbaseDerivativesOrderType.StopMarket or CoinbaseDerivativesOrderType.TakeMarket or CoinbaseDerivativesOrderType.TrailingStop => SharedOrderType.Market,
                _ => SharedOrderType.Other
            };
        }

        internal static SharedOrderStatus MapOrderStatus(CoinbaseDerivativesOrderStatus? status)
            => status switch
            {
                CoinbaseDerivativesOrderStatus.Open or CoinbaseDerivativesOrderStatus.Triggered or CoinbaseDerivativesOrderStatus.Untriggered => SharedOrderStatus.Open,
                CoinbaseDerivativesOrderStatus.Filled => SharedOrderStatus.Filled,
                CoinbaseDerivativesOrderStatus.Cancelled or CoinbaseDerivativesOrderStatus.Rejected => SharedOrderStatus.Canceled,
                _ => SharedOrderStatus.Unknown
            };

        internal static CoinbaseDerivativesTimeInForce? MapTimeInForce(SharedTimeInForce? timeInForce)
            => timeInForce switch
            {
                SharedTimeInForce.GoodTillCanceled => CoinbaseDerivativesTimeInForce.GoodTillCanceled,
                SharedTimeInForce.ImmediateOrCancel => CoinbaseDerivativesTimeInForce.ImmediateOrCancel,
                SharedTimeInForce.FillOrKill => CoinbaseDerivativesTimeInForce.FillOrKill,
                _ => null
            };

        internal static SharedTimeInForce? MapTimeInForce(CoinbaseDerivativesTimeInForce? timeInForce)
            => timeInForce switch
            {
                CoinbaseDerivativesTimeInForce.GoodTillCanceled => SharedTimeInForce.GoodTillCanceled,
                CoinbaseDerivativesTimeInForce.ImmediateOrCancel => SharedTimeInForce.ImmediateOrCancel,
                CoinbaseDerivativesTimeInForce.FillOrKill => SharedTimeInForce.FillOrKill,
                _ => null
            };

        internal static SharedOrderSide MapSide(CoinbaseDerivativesOrderSide? side)
            => side == CoinbaseDerivativesOrderSide.Buy ? SharedOrderSide.Buy : SharedOrderSide.Sell;

        internal static SharedOrderQuantity MapQuantity(decimal? quantity, decimal? contracts = null)
            => new SharedOrderQuantity(quantity, contractQuantity: contracts);
    }
}
