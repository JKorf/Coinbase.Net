using Coinbase.Net.Enums;
using Coinbase.Net.Interfaces.Clients.GlobalDerivativesApi;
using Coinbase.Net.Objects.Models;
using CryptoExchange.Net.Converters.SystemTextJson;
using CryptoExchange.Net.Objects;
using CryptoExchange.Net.Objects.Sockets;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Coinbase.Net.Clients.GlobalDerivativesApi
{
    internal class CoinbaseSocketClientGlobalDerivativesApiTrading : ICoinbaseSocketClientGlobalDerivativesApiTrading
    {
        private readonly CoinbaseSocketClientGlobalDerivativesApi _baseClient;

        public CoinbaseSocketClientGlobalDerivativesApiTrading(CoinbaseSocketClientGlobalDerivativesApi baseClient)
        {
            _baseClient = baseClient;
        }

        /// <inheritdoc />
        public Task<WebSocketResult<UpdateSubscription>> SubscribeToUserChangesUpdatesAsync(
            string symbol,
            Action<DataEvent<CoinbaseDerivativesUserChanges>> onMessage,
            CoinbaseDerivativesTickerUpdateInterval interval = CoinbaseDerivativesTickerUpdateInterval.HundredMilliseconds,
            CancellationToken ct = default)
            => _baseClient.SubscribeChannelAsync(
                $"user.changes.{symbol}.{EnumConverter.GetString(interval)}",
                onMessage,
                ct,
                authenticated: true,
                symbol: symbol);

        /// <inheritdoc />
        public Task<WebSocketResult<UpdateSubscription>> SubscribeToUserChangesUpdatesByAssetAsync(
            CoinbaseDerivativesSymbolKind kind,
            string asset,
            Action<DataEvent<CoinbaseDerivativesUserChanges>> onMessage,
            CoinbaseDerivativesTickerUpdateInterval interval = CoinbaseDerivativesTickerUpdateInterval.HundredMilliseconds,
            CancellationToken ct = default)
            => _baseClient.SubscribeChannelAsync(
                $"user.changes.{EnumConverter.GetString(kind)}.{asset}.{EnumConverter.GetString(interval)}",
                onMessage,
                ct,
                authenticated: true,
                dataSymbol: data => data.Symbol);

        /// <inheritdoc />
        public Task<WebSocketResult<UpdateSubscription>> SubscribeToIsolatedUserChangesUpdatesAsync(
            string symbol,
            Action<DataEvent<CoinbaseDerivativesUserChanges>> onMessage,
            CoinbaseDerivativesTickerUpdateInterval interval = CoinbaseDerivativesTickerUpdateInterval.HundredMilliseconds,
            CancellationToken ct = default)
            => _baseClient.SubscribeChannelAsync(
                $"user.isolated.changes.{symbol}.{EnumConverter.GetString(interval)}",
                onMessage,
                ct,
                authenticated: true,
                symbol: symbol);

        /// <inheritdoc />
        public Task<WebSocketResult<UpdateSubscription>> SubscribeToIsolatedUserChangesUpdatesByAssetAsync(
            CoinbaseDerivativesSymbolKind kind,
            string asset,
            Action<DataEvent<CoinbaseDerivativesUserChanges>> onMessage,
            CoinbaseDerivativesTickerUpdateInterval interval = CoinbaseDerivativesTickerUpdateInterval.HundredMilliseconds,
            CancellationToken ct = default)
            => _baseClient.SubscribeChannelAsync(
                $"user.isolated.changes.{EnumConverter.GetString(kind)}.{asset}.{EnumConverter.GetString(interval)}",
                onMessage,
                ct,
                authenticated: true,
                dataSymbol: data => data.Symbol);

        /// <inheritdoc />
        public Task<QueryResult<CoinbaseDerivativesOrderResult>> PlaceBuyOrderAsync(
            string symbol,
            decimal? quantity = null,
            decimal? contractQuantity = null,
            CoinbaseDerivativesOrderType? orderType = null,
            string? label = null,
            decimal? price = null,
            CoinbaseDerivativesTimeInForce? timeInForce = null,
            decimal? displayQuantity = null,
            bool? postOnly = null,
            bool? rejectPostOnly = null,
            bool? reduceOnly = null,
            decimal? triggerPrice = null,
            decimal? triggerOffset = null,
            CoinbaseDerivativesTriggerPriceType? trigger = null,
            CoinbaseDerivativesAdvancedOrderPriceType? advancedPriceType = null,
            bool? mmp = null,
            DateTime? validUntil = null,
            CoinbaseDerivativesLinkedOrderType? linkedOrderType = null,
            CoinbaseDerivativesTriggerFillCondition? triggerFillCondition = null,
            CoinbaseDerivativesLinkedOrderConfiguration[]? linkedOrders = null,
            bool? isolated = null,
            decimal? allocatedMargin = null,
            CancellationToken ct = default)
        {
            var parameters = new Parameters(ParameterSerializationSettings.Default);
            parameters.Add("instrument_name", symbol);
            parameters.Add("amount", quantity);
            parameters.Add("contracts", contractQuantity);
            parameters.Add("type", orderType);
            parameters.Add("label", label);
            parameters.Add("price", price);
            parameters.Add("time_in_force", timeInForce);
            parameters.Add("display_amount", displayQuantity);
            parameters.Add("post_only", postOnly);
            parameters.Add("reject_post_only", rejectPostOnly);
            parameters.Add("reduce_only", reduceOnly);
            parameters.Add("trigger_price", triggerPrice);
            parameters.Add("trigger_offset", triggerOffset);
            parameters.Add("trigger", trigger);
            parameters.Add("advanced", advancedPriceType);
            parameters.Add("mmp", mmp);
            parameters.Add("valid_until", validUntil);
            parameters.Add("linked_order_type", linkedOrderType);
            parameters.Add("trigger_fill_condition", triggerFillCondition);
            parameters.AddArray("otoco_config", linkedOrders);
            parameters.Add("isolated", isolated);
            parameters.Add("allocated_margin", allocatedMargin);
            return _baseClient.QueryAsync<CoinbaseDerivativesOrderResult>("private/buy", parameters, ct, authenticated: true);
        }

        /// <inheritdoc />
        public Task<QueryResult<CoinbaseDerivativesOrderResult>> PlaceSellOrderAsync(
            string symbol,
            decimal? quantity = null,
            decimal? contractQuantity = null,
            CoinbaseDerivativesOrderType? orderType = null,
            string? label = null,
            decimal? price = null,
            CoinbaseDerivativesTimeInForce? timeInForce = null,
            decimal? displayQuantity = null,
            bool? postOnly = null,
            bool? rejectPostOnly = null,
            bool? reduceOnly = null,
            decimal? triggerPrice = null,
            decimal? triggerOffset = null,
            CoinbaseDerivativesTriggerPriceType? trigger = null,
            CoinbaseDerivativesAdvancedOrderPriceType? advancedPriceType = null,
            bool? mmp = null,
            DateTime? validUntil = null,
            CoinbaseDerivativesLinkedOrderType? linkedOrderType = null,
            CoinbaseDerivativesTriggerFillCondition? triggerFillCondition = null,
            CoinbaseDerivativesLinkedOrderConfiguration[]? linkedOrders = null,
            bool? isolated = null,
            decimal? allocatedMargin = null,
            CancellationToken ct = default)
        {
            var parameters = new Parameters(ParameterSerializationSettings.Default);
            parameters.Add("instrument_name", symbol);
            parameters.Add("amount", quantity);
            parameters.Add("contracts", contractQuantity);
            parameters.Add("type", orderType);
            parameters.Add("label", label);
            parameters.Add("price", price);
            parameters.Add("time_in_force", timeInForce);
            parameters.Add("display_amount", displayQuantity);
            parameters.Add("post_only", postOnly);
            parameters.Add("reject_post_only", rejectPostOnly);
            parameters.Add("reduce_only", reduceOnly);
            parameters.Add("trigger_price", triggerPrice);
            parameters.Add("trigger_offset", triggerOffset);
            parameters.Add("trigger", trigger);
            parameters.Add("advanced", advancedPriceType);
            parameters.Add("mmp", mmp);
            parameters.Add("valid_until", validUntil);
            parameters.Add("linked_order_type", linkedOrderType);
            parameters.Add("trigger_fill_condition", triggerFillCondition);
            parameters.AddArray("otoco_config", linkedOrders);
            parameters.Add("isolated", isolated);
            parameters.Add("allocated_margin", allocatedMargin);
            return _baseClient.QueryAsync<CoinbaseDerivativesOrderResult>("private/sell", parameters, ct, authenticated: true);
        }

        /// <inheritdoc />
        public Task<QueryResult<CoinbaseDerivativesOrder>> GetOrderAsync(
            string orderId,
            bool? isolated = null,
            CancellationToken ct = default)
        {
            var parameters = new Parameters(ParameterSerializationSettings.Default);
            parameters.Add("order_id", orderId);
            parameters.Add("isolated", isolated);
            return _baseClient.QueryAsync<CoinbaseDerivativesOrder>("private/get_order_state", parameters, ct, authenticated: true);
        }

        /// <inheritdoc />
        public Task<QueryResult<CoinbaseDerivativesOrder[]>> GetOrdersByLabelAsync(
            string asset,
            string label,
            bool? includeIsolated = null,
            CancellationToken ct = default)
        {
            var parameters = new Parameters(ParameterSerializationSettings.Default);
            parameters.Add("currency", asset);
            parameters.Add("label", label);
            parameters.Add("include_isolated", includeIsolated);
            return _baseClient.QueryAsync<CoinbaseDerivativesOrder[]>("private/get_order_state_by_label", parameters, ct, authenticated: true);
        }

        /// <inheritdoc />
        public Task<QueryResult<CoinbaseDerivativesOrder[]>> GetOpenOrdersAsync(
            long? subaccountId = null,
            CoinbaseDerivativesSymbolKind? kind = null,
            CoinbaseDerivativesOpenOrderType? orderType = null,
            bool? includeIsolated = null,
            CancellationToken ct = default)
        {
            var parameters = new Parameters(ParameterSerializationSettings.Default);
            parameters.Add("subaccount_id", subaccountId);
            parameters.Add("kind", kind);
            parameters.Add("type", orderType);
            parameters.Add("include_isolated", includeIsolated);
            return _baseClient.QueryAsync<CoinbaseDerivativesOrder[]>("private/get_open_orders", parameters, ct, authenticated: true);
        }

        /// <inheritdoc />
        public Task<QueryResult<CoinbaseDerivativesOrderResult>> EditOrderAsync(
            string orderId,
            decimal? quantity = null,
            decimal? contractQuantity = null,
            decimal? price = null,
            bool? postOnly = null,
            bool? reduceOnly = null,
            bool? rejectPostOnly = null,
            CoinbaseDerivativesAdvancedOrderPriceType? advancedPriceType = null,
            decimal? triggerPrice = null,
            decimal? triggerOffset = null,
            bool? mmp = null,
            DateTime? validUntil = null,
            decimal? displayQuantity = null,
            bool? isolated = null,
            decimal? allocatedMargin = null,
            CancellationToken ct = default)
        {
            var parameters = new Parameters(ParameterSerializationSettings.Default);
            parameters.Add("order_id", orderId);
            parameters.Add("amount", quantity);
            parameters.Add("contracts", contractQuantity);
            parameters.Add("price", price);
            parameters.Add("post_only", postOnly);
            parameters.Add("reduce_only", reduceOnly);
            parameters.Add("reject_post_only", rejectPostOnly);
            parameters.Add("advanced", advancedPriceType);
            parameters.Add("trigger_price", triggerPrice);
            parameters.Add("trigger_offset", triggerOffset);
            parameters.Add("mmp", mmp);
            parameters.Add("valid_until", validUntil);
            parameters.Add("display_amount", displayQuantity);
            parameters.Add("isolated", isolated);
            parameters.Add("allocated_margin", allocatedMargin);
            return _baseClient.QueryAsync<CoinbaseDerivativesOrderResult>("private/edit", parameters, ct, authenticated: true);
        }

        /// <inheritdoc />
        public Task<QueryResult<CoinbaseDerivativesOrder>> CancelOrderAsync(
            string orderId,
            bool? isolated = null,
            CancellationToken ct = default)
        {
            var parameters = new Parameters(ParameterSerializationSettings.Default);
            parameters.Add("order_id", orderId);
            parameters.Add("isolated", isolated);
            return _baseClient.QueryAsync<CoinbaseDerivativesOrder>("private/cancel", parameters, ct, authenticated: true);
        }

        /// <inheritdoc />
        public Task<QueryResult<CoinbaseDerivativesCancelResult>> CancelAllOrdersBySymbolAsync(
            string symbol,
            CoinbaseDerivativesCancelOrderType? orderType = null,
            bool? detailed = null,
            bool? includeCombos = null,
            bool? freezeQuotes = null,
            bool? includeIsolated = null,
            CancellationToken ct = default)
        {
            var parameters = new Parameters(ParameterSerializationSettings.Default);
            parameters.Add("instrument_name", symbol);
            parameters.Add("type", orderType);
            parameters.Add("detailed", detailed);
            parameters.Add("include_combos", includeCombos);
            parameters.Add("freeze_quotes", freezeQuotes);
            parameters.Add("include_isolated", includeIsolated);
            return _baseClient.QueryAsync<CoinbaseDerivativesCancelResult>("private/cancel_all_by_instrument", parameters, ct, authenticated: true);
        }
    }
}
