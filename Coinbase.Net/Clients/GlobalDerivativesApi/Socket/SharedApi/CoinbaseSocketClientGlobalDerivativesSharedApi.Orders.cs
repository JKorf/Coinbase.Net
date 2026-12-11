using Coinbase.Net.Enums;
using Coinbase.Net.Objects.Models;
using CryptoExchange.Net.Objects;
using CryptoExchange.Net.SharedApis;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using static Coinbase.Net.Clients.GlobalDerivativesApi.CoinbaseRestClientGlobalDerivativesSharedApi;

namespace Coinbase.Net.Clients.GlobalDerivativesApi
{
    internal partial class CoinbaseSocketClientGlobalDerivativesSharedApi
    {
        private QueryResult<SharedId> MapOrderId(QueryResult<CoinbaseDerivativesOrderResult> result)
        {
            if (!result.Success)
                return QueryResult.Fail<SharedId>(result);

            return result.Data.Order == null
                ? QueryResult.Fail<SharedId>(result, new DeserializeError("Coinbase did not return an order"))
                : QueryResult.Ok(result, new SharedId(result.Data.Order.OrderId));
        }

        private async Task<QueryResult<CoinbaseDerivativesOrder>> GetOrderByLabelAsync(SharedSymbol symbol, string label, CancellationToken ct)
        {
            var asset = symbol.QuoteAsset;
            var result = await _api.Trading.GetOrdersByLabelAsync(CoinbaseExchange.AssetAliases.CommonToExchangeName(asset.ToUpperInvariant()), label, ct: ct).ConfigureAwait(false);
            if (!result.Success)
                return QueryResult.Fail<CoinbaseDerivativesOrder>(result);

            var name = symbol.GetSymbol(FormatSymbol);
            var orders = result.Data.Where(order => order.Symbol == name && order.Label == label).Take(2).ToArray();
            if (orders.Length != 1)
                return QueryResult.Fail<CoinbaseDerivativesOrder>(result, ArgumentError.Invalid(nameof(label), "The label must identify exactly one order on the requested symbol"));

            return QueryResult.Ok(result, orders[0]);
        }

        public string GenerateClientOrderId() => Guid.NewGuid().ToString("N");

        private async Task<QueryResult<SharedId>> EditSharedOrderAsync(EditOrderRequest request, bool byLabel, CancellationToken ct)
        {
            var quantity = request.Quantity?.QuantityInBaseAsset;
            var contracts = quantity == null ? request.Quantity?.QuantityInContracts : null;
            if (request.Quantity != null && quantity is not > 0 && contracts is not > 0)
                return QueryResult.Fail<SharedId>(Exchange, ArgumentError.Invalid(nameof(request.Quantity), "Supply a positive native order quantity"));

            var orderId = request.OrderId;
            if (byLabel || request.Quantity == null)
            {
                var existing = byLabel
                    ? await GetOrderByLabelAsync(request.Symbol!, orderId, ct).ConfigureAwait(false)
                    : await _api.Trading.GetOrderAsync(orderId, ct: ct).ConfigureAwait(false);
                if (!existing.Success)
                    return QueryResult.Fail<SharedId>(existing);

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

        private Task<QueryResult<CoinbaseDerivativesOrderResult>> PlaceOrderAsync(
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
    }
}
