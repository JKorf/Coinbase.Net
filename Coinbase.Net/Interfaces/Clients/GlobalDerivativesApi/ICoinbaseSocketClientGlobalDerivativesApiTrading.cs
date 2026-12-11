using Coinbase.Net.Enums;
using Coinbase.Net.Objects.Models;
using CryptoExchange.Net.Objects;
using CryptoExchange.Net.Objects.Sockets;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Coinbase.Net.Interfaces.Clients.GlobalDerivativesApi
{
    /// <summary>
    /// Global Derivatives Trading subscriptions
    /// </summary>
    public interface ICoinbaseSocketClientGlobalDerivativesApiTrading
    {
        /// <summary>
        /// Subscribe to orders, fills, and positions by symbol
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.cdp.coinbase.com/api-reference/coinbase-deribit-app-api/websocket/user/userchangesinstrument_nameinterval" /><br />
        /// Endpoint:<br />
        /// WSS user.changes.{symbol}.{interval}
        /// </para>
        /// </summary>
        /// <param name="symbol">The symbol</param>
        /// <param name="onMessage">The update handler</param>
        /// <param name="interval">The update interval</param>
        /// <param name="ct">The cancellation token</param>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToUserChangesUpdatesAsync(
            string symbol,
            Action<DataEvent<CoinbaseDerivativesUserChanges>> onMessage,
            CoinbaseDerivativesTickerUpdateInterval interval = CoinbaseDerivativesTickerUpdateInterval.HundredMilliseconds,
            CancellationToken ct = default);

        /// <summary>
        /// Subscribe to orders, fills, and positions by instrument kind and asset
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.cdp.coinbase.com/api-reference/coinbase-deribit-app-api/websocket/user/userchangeskindcurrencyinterval" /><br />
        /// Endpoint:<br />
        /// WSS user.changes.{kind}.{asset}.{interval}
        /// </para>
        /// </summary>
        /// <param name="kind">The instrument kind</param>
        /// <param name="asset">The asset filter or any for all assets</param>
        /// <param name="onMessage">The update handler</param>
        /// <param name="interval">The update interval</param>
        /// <param name="ct">The cancellation token</param>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToUserChangesUpdatesByAssetAsync(
            CoinbaseDerivativesSymbolKind kind,
            string asset,
            Action<DataEvent<CoinbaseDerivativesUserChanges>> onMessage,
            CoinbaseDerivativesTickerUpdateInterval interval = CoinbaseDerivativesTickerUpdateInterval.HundredMilliseconds,
            CancellationToken ct = default);

        /// <summary>
        /// Subscribe to isolated-margin orders, fills, and positions by symbol
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.cdp.coinbase.com/api-reference/coinbase-deribit-app-api/websocket/user/userisolatedchangesinstrument_nameinterval" /><br />
        /// Endpoint:<br />
        /// WSS user.isolated.changes.{symbol}.{interval}
        /// </para>
        /// </summary>
        /// <param name="symbol">The symbol</param>
        /// <param name="onMessage">The update handler</param>
        /// <param name="interval">The update interval</param>
        /// <param name="ct">The cancellation token</param>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToIsolatedUserChangesUpdatesAsync(
            string symbol,
            Action<DataEvent<CoinbaseDerivativesUserChanges>> onMessage,
            CoinbaseDerivativesTickerUpdateInterval interval = CoinbaseDerivativesTickerUpdateInterval.HundredMilliseconds,
            CancellationToken ct = default);

        /// <summary>
        /// Subscribe to isolated-margin orders, fills, and positions by instrument kind and asset
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.cdp.coinbase.com/api-reference/coinbase-deribit-app-api/websocket/user/userisolatedchangeskindcurrencyinterval" /><br />
        /// Endpoint:<br />
        /// WSS user.isolated.changes.{kind}.{asset}.{interval}
        /// </para>
        /// </summary>
        /// <param name="kind">The instrument kind</param>
        /// <param name="asset">The asset filter or any for all assets</param>
        /// <param name="onMessage">The update handler</param>
        /// <param name="interval">The update interval</param>
        /// <param name="ct">The cancellation token</param>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToIsolatedUserChangesUpdatesByAssetAsync(
            CoinbaseDerivativesSymbolKind kind,
            string asset,
            Action<DataEvent<CoinbaseDerivativesUserChanges>> onMessage,
            CoinbaseDerivativesTickerUpdateInterval interval = CoinbaseDerivativesTickerUpdateInterval.HundredMilliseconds,
            CancellationToken ct = default);

        /// <summary>
        /// Place Buy Order
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.cdp.coinbase.com/api-reference/trading/private-buy" /><br />
        /// Endpoint:<br />
        /// WSS private/buy
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>instrument_name</c>"] Symbol</param>
        /// <param name="quantity">["<c>amount</c>"] Quantity</param>
        /// <param name="contractQuantity">["<c>contracts</c>"] Contract Quantity</param>
        /// <param name="orderType">["<c>type</c>"] Order Type</param>
        /// <param name="label">["<c>label</c>"] Label</param>
        /// <param name="price">["<c>price</c>"] Price</param>
        /// <param name="timeInForce">["<c>time_in_force</c>"] Time In Force</param>
        /// <param name="displayQuantity">["<c>display_amount</c>"] Display Quantity</param>
        /// <param name="postOnly">["<c>post_only</c>"] Post Only</param>
        /// <param name="rejectPostOnly">["<c>reject_post_only</c>"] Reject Post Only</param>
        /// <param name="reduceOnly">["<c>reduce_only</c>"] Reduce Only</param>
        /// <param name="triggerPrice">["<c>trigger_price</c>"] Trigger Price</param>
        /// <param name="triggerOffset">["<c>trigger_offset</c>"] Trigger Offset</param>
        /// <param name="trigger">["<c>trigger</c>"] Trigger</param>
        /// <param name="advancedPriceType">["<c>advanced</c>"] Advanced Price Type</param>
        /// <param name="mmp">["<c>mmp</c>"] Mmp</param>
        /// <param name="validUntil">["<c>valid_until</c>"] Valid Until</param>
        /// <param name="linkedOrderType">["<c>linked_order_type</c>"] Linked Order Type</param>
        /// <param name="triggerFillCondition">["<c>trigger_fill_condition</c>"] Trigger Fill Condition</param>
        /// <param name="linkedOrders">["<c>otoco_config</c>"] Linked Orders</param>
        /// <param name="isolated">["<c>isolated</c>"] Isolated</param>
        /// <param name="allocatedMargin">["<c>allocated_margin</c>"] Allocated Margin</param>
        /// <param name="ct">Cancellation token</param>
        Task<QueryResult<CoinbaseDerivativesOrderResult>> PlaceBuyOrderAsync(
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
            CancellationToken ct = default);

        /// <summary>
        /// Place Sell Order
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.cdp.coinbase.com/api-reference/trading/private-sell" /><br />
        /// Endpoint:<br />
        /// WSS private/sell
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>instrument_name</c>"] Symbol</param>
        /// <param name="quantity">["<c>amount</c>"] Quantity</param>
        /// <param name="contractQuantity">["<c>contracts</c>"] Contract Quantity</param>
        /// <param name="orderType">["<c>type</c>"] Order Type</param>
        /// <param name="label">["<c>label</c>"] Label</param>
        /// <param name="price">["<c>price</c>"] Price</param>
        /// <param name="timeInForce">["<c>time_in_force</c>"] Time In Force</param>
        /// <param name="displayQuantity">["<c>display_amount</c>"] Display Quantity</param>
        /// <param name="postOnly">["<c>post_only</c>"] Post Only</param>
        /// <param name="rejectPostOnly">["<c>reject_post_only</c>"] Reject Post Only</param>
        /// <param name="reduceOnly">["<c>reduce_only</c>"] Reduce Only</param>
        /// <param name="triggerPrice">["<c>trigger_price</c>"] Trigger Price</param>
        /// <param name="triggerOffset">["<c>trigger_offset</c>"] Trigger Offset</param>
        /// <param name="trigger">["<c>trigger</c>"] Trigger</param>
        /// <param name="advancedPriceType">["<c>advanced</c>"] Advanced Price Type</param>
        /// <param name="mmp">["<c>mmp</c>"] Mmp</param>
        /// <param name="validUntil">["<c>valid_until</c>"] Valid Until</param>
        /// <param name="linkedOrderType">["<c>linked_order_type</c>"] Linked Order Type</param>
        /// <param name="triggerFillCondition">["<c>trigger_fill_condition</c>"] Trigger Fill Condition</param>
        /// <param name="linkedOrders">["<c>otoco_config</c>"] Linked Orders</param>
        /// <param name="isolated">["<c>isolated</c>"] Isolated</param>
        /// <param name="allocatedMargin">["<c>allocated_margin</c>"] Allocated Margin</param>
        /// <param name="ct">Cancellation token</param>
        Task<QueryResult<CoinbaseDerivativesOrderResult>> PlaceSellOrderAsync(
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
            CancellationToken ct = default);

        /// <summary>
        /// Get Order
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.cdp.coinbase.com/api-reference/trading/private-get_order_state" /><br />
        /// Endpoint:<br />
        /// WSS private/get_order_state
        /// </para>
        /// </summary>
        /// <param name="orderId">["<c>order_id</c>"] Order Id</param>
        /// <param name="isolated">["<c>isolated</c>"] Isolated</param>
        /// <param name="ct">Cancellation token</param>
        Task<QueryResult<CoinbaseDerivativesOrder>> GetOrderAsync(
            string orderId,
            bool? isolated = null,
            CancellationToken ct = default);

        /// <summary>
        /// Get Orders By Label
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.cdp.coinbase.com/api-reference/trading/private-get_order_state_by_label" /><br />
        /// Endpoint:<br />
        /// WSS private/get_order_state_by_label
        /// </para>
        /// </summary>
        /// <param name="asset">["<c>currency</c>"] Asset</param>
        /// <param name="label">["<c>label</c>"] Label</param>
        /// <param name="includeIsolated">["<c>include_isolated</c>"] Include Isolated</param>
        /// <param name="ct">Cancellation token</param>
        Task<QueryResult<CoinbaseDerivativesOrder[]>> GetOrdersByLabelAsync(
            string asset,
            string label,
            bool? includeIsolated = null,
            CancellationToken ct = default);

        /// <summary>
        /// Get Open Orders
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.cdp.coinbase.com/api-reference/trading/private-get_open_orders" /><br />
        /// Endpoint:<br />
        /// WSS private/get_open_orders
        /// </para>
        /// </summary>
        /// <param name="subaccountId">["<c>subaccount_id</c>"] Subaccount Id</param>
        /// <param name="kind">["<c>kind</c>"] Kind</param>
        /// <param name="orderType">["<c>type</c>"] Order Type</param>
        /// <param name="includeIsolated">["<c>include_isolated</c>"] Include Isolated</param>
        /// <param name="ct">Cancellation token</param>
        Task<QueryResult<CoinbaseDerivativesOrder[]>> GetOpenOrdersAsync(
            long? subaccountId = null,
            CoinbaseDerivativesSymbolKind? kind = null,
            CoinbaseDerivativesOpenOrderType? orderType = null,
            bool? includeIsolated = null,
            CancellationToken ct = default);

        /// <summary>
        /// Edit Order
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.cdp.coinbase.com/api-reference/trading/private-edit" /><br />
        /// Endpoint:<br />
        /// WSS private/edit
        /// </para>
        /// </summary>
        /// <param name="orderId">["<c>order_id</c>"] Order Id</param>
        /// <param name="quantity">["<c>amount</c>"] Quantity</param>
        /// <param name="contractQuantity">["<c>contracts</c>"] Contract Quantity</param>
        /// <param name="price">["<c>price</c>"] Price</param>
        /// <param name="postOnly">["<c>post_only</c>"] Post Only</param>
        /// <param name="reduceOnly">["<c>reduce_only</c>"] Reduce Only</param>
        /// <param name="rejectPostOnly">["<c>reject_post_only</c>"] Reject Post Only</param>
        /// <param name="advancedPriceType">["<c>advanced</c>"] Advanced Price Type</param>
        /// <param name="triggerPrice">["<c>trigger_price</c>"] Trigger Price</param>
        /// <param name="triggerOffset">["<c>trigger_offset</c>"] Trigger Offset</param>
        /// <param name="mmp">["<c>mmp</c>"] Mmp</param>
        /// <param name="validUntil">["<c>valid_until</c>"] Valid Until</param>
        /// <param name="displayQuantity">["<c>display_amount</c>"] Display Quantity</param>
        /// <param name="isolated">["<c>isolated</c>"] Isolated</param>
        /// <param name="allocatedMargin">["<c>allocated_margin</c>"] Allocated Margin</param>
        /// <param name="ct">Cancellation token</param>
        Task<QueryResult<CoinbaseDerivativesOrderResult>> EditOrderAsync(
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
            CancellationToken ct = default);

        /// <summary>
        /// Cancel Order
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.cdp.coinbase.com/api-reference/trading/private-cancel" /><br />
        /// Endpoint:<br />
        /// WSS private/cancel
        /// </para>
        /// </summary>
        /// <param name="orderId">["<c>order_id</c>"] Order Id</param>
        /// <param name="isolated">["<c>isolated</c>"] Isolated</param>
        /// <param name="ct">Cancellation token</param>
        Task<QueryResult<CoinbaseDerivativesOrder>> CancelOrderAsync(
            string orderId,
            bool? isolated = null,
            CancellationToken ct = default);

        /// <summary>
        /// Cancel All Orders By Symbol
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.cdp.coinbase.com/api-reference/trading/private-cancel_all_by_instrument" /><br />
        /// Endpoint:<br />
        /// WSS private/cancel_all_by_instrument
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>instrument_name</c>"] Symbol</param>
        /// <param name="orderType">["<c>type</c>"] Order Type</param>
        /// <param name="detailed">["<c>detailed</c>"] Detailed</param>
        /// <param name="includeCombos">["<c>include_combos</c>"] Include Combos</param>
        /// <param name="freezeQuotes">["<c>freeze_quotes</c>"] Freeze Quotes</param>
        /// <param name="includeIsolated">["<c>include_isolated</c>"] Include Isolated</param>
        /// <param name="ct">Cancellation token</param>
        Task<QueryResult<CoinbaseDerivativesCancelResult>> CancelAllOrdersBySymbolAsync(
            string symbol,
            CoinbaseDerivativesCancelOrderType? orderType = null,
            bool? detailed = null,
            bool? includeCombos = null,
            bool? freezeQuotes = null,
            bool? includeIsolated = null,
            CancellationToken ct = default);
    }
}
