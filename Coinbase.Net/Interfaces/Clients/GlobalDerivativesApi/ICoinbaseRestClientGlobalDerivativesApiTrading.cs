using System;
using Coinbase.Net.Enums;
using Coinbase.Net.Objects.Models;
using CryptoExchange.Net.Objects;
using System.Threading;
using System.Threading.Tasks;

namespace Coinbase.Net.Interfaces.Clients.GlobalDerivativesApi
{
    /// <summary>
    /// Global Derivatives trading endpoints
    /// </summary>
    public interface ICoinbaseRestClientGlobalDerivativesApiTrading
    {
        /// <summary>
        /// Get the position for a symbol
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.cdp.coinbase.com/api-reference/account-management/private-get_position" /><br />
        /// Endpoint:<br />
        /// POST /api/v2/private/get_position
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>instrument_name</c>"] Symbol</param>
        /// <param name="includeIsolated">["<c>include_isolated</c>"] Get the position from the isolated-margin subaccount bound to this symbol</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<CoinbaseDerivativesPosition>> GetPositionAsync(
            string symbol,
            bool? includeIsolated = null,
            CancellationToken ct = default);

        /// <summary>
        /// Get open derivatives positions
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.cdp.coinbase.com/api-reference/account-management/private-get_positions" /><br />
        /// Endpoint:<br />
        /// POST /api/v2/private/get_positions
        /// </para>
        /// </summary>
        /// <param name="asset">["<c>currency</c>"] Filter by asset</param>
        /// <param name="kind">["<c>kind</c>"] Filter by instrument kind</param>
        /// <param name="subaccountId">["<c>subaccount_id</c>"] Subaccount identifier</param>
        /// <param name="includeIsolated">["<c>include_isolated</c>"] Include isolated-margin positions</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<CoinbaseDerivativesPosition[]>> GetPositionsAsync(
            string? asset = null,
            CoinbaseDerivativesInstrumentKind? kind = null,
            long? subaccountId = null,
            bool? includeIsolated = null,
            CancellationToken ct = default);

        /// <summary>
        /// Place Buy Order
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.cdp.coinbase.com/api-reference/trading/private-buy" /><br />
        /// Endpoint:<br />
        /// POST /api/v2/private/buy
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
        Task<HttpResult<CoinbaseDerivativesOrderResult>> PlaceBuyOrderAsync(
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
        /// Cancel Order
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.cdp.coinbase.com/api-reference/trading/private-cancel" /><br />
        /// Endpoint:<br />
        /// POST /api/v2/private/cancel
        /// </para>
        /// </summary>
        /// <param name="orderId">["<c>order_id</c>"] Order Id</param>
        /// <param name="isolated">["<c>isolated</c>"] Isolated</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<CoinbaseDerivativesOrder>> CancelOrderAsync(
            string orderId,
            bool? isolated = null,
            CancellationToken ct = default);

        /// <summary>
        /// Cancel All Orders
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.cdp.coinbase.com/api-reference/trading/private-cancel_all" /><br />
        /// Endpoint:<br />
        /// POST /api/v2/private/cancel_all
        /// </para>
        /// </summary>
        /// <param name="detailed">["<c>detailed</c>"] Detailed</param>
        /// <param name="freezeQuotes">["<c>freeze_quotes</c>"] Freeze Quotes</param>
        /// <param name="includeIsolated">["<c>include_isolated</c>"] Include Isolated</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<CoinbaseDerivativesCancelResult>> CancelAllOrdersAsync(
            bool? detailed = null,
            bool? freezeQuotes = null,
            bool? includeIsolated = null,
            CancellationToken ct = default);

        /// <summary>
        /// Cancel All Orders By Asset
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.cdp.coinbase.com/api-reference/trading/private-cancel_all_by_currency" /><br />
        /// Endpoint:<br />
        /// POST /api/v2/private/cancel_all_by_currency
        /// </para>
        /// </summary>
        /// <param name="asset">["<c>currency</c>"] Asset</param>
        /// <param name="kind">["<c>kind</c>"] Kind</param>
        /// <param name="orderType">["<c>type</c>"] Order Type</param>
        /// <param name="detailed">["<c>detailed</c>"] Detailed</param>
        /// <param name="freezeQuotes">["<c>freeze_quotes</c>"] Freeze Quotes</param>
        /// <param name="includeIsolated">["<c>include_isolated</c>"] Include Isolated</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<CoinbaseDerivativesCancelResult>> CancelAllOrdersByAssetAsync(
            string asset,
            CoinbaseDerivativesTradeSymbolKind? kind = null,
            CoinbaseDerivativesCancelOrderType? orderType = null,
            bool? detailed = null,
            bool? freezeQuotes = null,
            bool? includeIsolated = null,
            CancellationToken ct = default);

        /// <summary>
        /// Cancel All Orders By Asset Pair
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.cdp.coinbase.com/api-reference/trading/private-cancel_all_by_currency_pair" /><br />
        /// Endpoint:<br />
        /// POST /api/v2/private/cancel_all_by_currency_pair
        /// </para>
        /// </summary>
        /// <param name="assetPair">["<c>currency_pair</c>"] Asset Pair</param>
        /// <param name="kind">["<c>kind</c>"] Kind</param>
        /// <param name="orderType">["<c>type</c>"] Order Type</param>
        /// <param name="detailed">["<c>detailed</c>"] Detailed</param>
        /// <param name="freezeQuotes">["<c>freeze_quotes</c>"] Freeze Quotes</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<CoinbaseDerivativesCancelResult>> CancelAllOrdersByAssetPairAsync(
            string assetPair,
            CoinbaseDerivativesTradeSymbolKind? kind = null,
            CoinbaseDerivativesCancelOrderType? orderType = null,
            bool? detailed = null,
            bool? freezeQuotes = null,
            CancellationToken ct = default);

        /// <summary>
        /// Cancel All Orders By Symbol
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.cdp.coinbase.com/api-reference/trading/private-cancel_all_by_instrument" /><br />
        /// Endpoint:<br />
        /// POST /api/v2/private/cancel_all_by_instrument
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>instrument_name</c>"] Symbol</param>
        /// <param name="orderType">["<c>type</c>"] Order Type</param>
        /// <param name="detailed">["<c>detailed</c>"] Detailed</param>
        /// <param name="includeCombos">["<c>include_combos</c>"] Include Combos</param>
        /// <param name="freezeQuotes">["<c>freeze_quotes</c>"] Freeze Quotes</param>
        /// <param name="includeIsolated">["<c>include_isolated</c>"] Include Isolated</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<CoinbaseDerivativesCancelResult>> CancelAllOrdersBySymbolAsync(
            string symbol,
            CoinbaseDerivativesCancelOrderType? orderType = null,
            bool? detailed = null,
            bool? includeCombos = null,
            bool? freezeQuotes = null,
            bool? includeIsolated = null,
            CancellationToken ct = default);

        /// <summary>
        /// Cancel All Orders By Kind Or Type
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.cdp.coinbase.com/api-reference/trading/private-cancel_all_by_kind_or_type" /><br />
        /// Endpoint:<br />
        /// POST /api/v2/private/cancel_all_by_kind_or_type
        /// </para>
        /// </summary>
        /// <param name="asset">["<c>currency</c>"] Asset</param>
        /// <param name="kind">["<c>kind</c>"] Kind</param>
        /// <param name="orderType">["<c>type</c>"] Order Type</param>
        /// <param name="detailed">["<c>detailed</c>"] Detailed</param>
        /// <param name="freezeQuotes">["<c>freeze_quotes</c>"] Freeze Quotes</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<CoinbaseDerivativesCancelResult>> CancelAllOrdersByKindOrTypeAsync(
            string asset,
            CoinbaseDerivativesTradeSymbolKind? kind = null,
            CoinbaseDerivativesCancelOrderType? orderType = null,
            bool? detailed = null,
            bool? freezeQuotes = null,
            CancellationToken ct = default);

        /// <summary>
        /// Cancel All Orders By Kind Or Type
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.cdp.coinbase.com/api-reference/trading/private-cancel_all_by_kind_or_type" /><br />
        /// Endpoint:<br />
        /// POST /api/v2/private/cancel_all_by_kind_or_type
        /// </para>
        /// </summary>
        /// <param name="assets">["<c>currency</c>"] Assets</param>
        /// <param name="kind">["<c>kind</c>"] Kind</param>
        /// <param name="orderType">["<c>type</c>"] Order Type</param>
        /// <param name="detailed">["<c>detailed</c>"] Detailed</param>
        /// <param name="freezeQuotes">["<c>freeze_quotes</c>"] Freeze Quotes</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<CoinbaseDerivativesCancelResult>> CancelAllOrdersByKindOrTypeAsync(
            string[] assets,
            CoinbaseDerivativesTradeSymbolKind? kind = null,
            CoinbaseDerivativesCancelOrderType? orderType = null,
            bool? detailed = null,
            bool? freezeQuotes = null,
            CancellationToken ct = default);

        /// <summary>
        /// Cancel Orders By Label
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.cdp.coinbase.com/api-reference/trading/private-cancel_by_label" /><br />
        /// Endpoint:<br />
        /// POST /api/v2/private/cancel_by_label
        /// </para>
        /// </summary>
        /// <param name="label">["<c>label</c>"] Label</param>
        /// <param name="asset">["<c>currency</c>"] Asset</param>
        /// <param name="includeIsolated">["<c>include_isolated</c>"] Include Isolated</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<int>> CancelOrdersByLabelAsync(
            string label,
            string? asset = null,
            bool? includeIsolated = null,
            CancellationToken ct = default);

        /// <summary>
        /// Close Position
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.cdp.coinbase.com/api-reference/trading/private-close_position" /><br />
        /// Endpoint:<br />
        /// POST /api/v2/private/close_position
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>instrument_name</c>"] Symbol</param>
        /// <param name="orderType">["<c>type</c>"] Order Type</param>
        /// <param name="price">["<c>price</c>"] Price</param>
        /// <param name="isolated">["<c>isolated</c>"] Isolated</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<CoinbaseDerivativesOrderResult>> ClosePositionAsync(
            string symbol,
            CoinbaseDerivativesClosePositionOrderType orderType,
            decimal? price = null,
            bool? isolated = null,
            CancellationToken ct = default);

        /// <summary>
        /// Create Combo
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.cdp.coinbase.com/api-reference/combo-books/private-create_combo" /><br />
        /// Endpoint:<br />
        /// POST /api/v2/private/create_combo
        /// </para>
        /// </summary>
        /// <param name="trades">["<c>trades</c>"] Trades</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<CoinbaseDerivativesCombo>> CreateComboAsync(
            CoinbaseDerivativesComboTrade[] trades,
            CancellationToken ct = default);

        /// <summary>
        /// Edit Order
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.cdp.coinbase.com/api-reference/trading/private-edit" /><br />
        /// Endpoint:<br />
        /// POST /api/v2/private/edit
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
        Task<HttpResult<CoinbaseDerivativesOrderResult>> EditOrderAsync(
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
        /// Edit Order By Label
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.cdp.coinbase.com/api-reference/trading/private-edit_by_label" /><br />
        /// Endpoint:<br />
        /// POST /api/v2/private/edit_by_label
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>instrument_name</c>"] Symbol</param>
        /// <param name="label">["<c>label</c>"] Label</param>
        /// <param name="quantity">["<c>amount</c>"] Quantity</param>
        /// <param name="contractQuantity">["<c>contracts</c>"] Contract Quantity</param>
        /// <param name="price">["<c>price</c>"] Price</param>
        /// <param name="postOnly">["<c>post_only</c>"] Post Only</param>
        /// <param name="reduceOnly">["<c>reduce_only</c>"] Reduce Only</param>
        /// <param name="rejectPostOnly">["<c>reject_post_only</c>"] Reject Post Only</param>
        /// <param name="advancedPriceType">["<c>advanced</c>"] Advanced Price Type</param>
        /// <param name="triggerPrice">["<c>trigger_price</c>"] Trigger Price</param>
        /// <param name="mmp">["<c>mmp</c>"] Mmp</param>
        /// <param name="validUntil">["<c>valid_until</c>"] Valid Until</param>
        /// <param name="isolated">["<c>isolated</c>"] Isolated</param>
        /// <param name="allocatedMargin">["<c>allocated_margin</c>"] Allocated Margin</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<CoinbaseDerivativesOrderResult>> EditOrderByLabelAsync(
            string symbol,
            string? label = null,
            decimal? quantity = null,
            decimal? contractQuantity = null,
            decimal? price = null,
            bool? postOnly = null,
            bool? reduceOnly = null,
            bool? rejectPostOnly = null,
            CoinbaseDerivativesAdvancedOrderPriceType? advancedPriceType = null,
            decimal? triggerPrice = null,
            bool? mmp = null,
            DateTime? validUntil = null,
            bool? isolated = null,
            decimal? allocatedMargin = null,
            CancellationToken ct = default);

        /// <summary>
        /// Get Leg Prices
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.cdp.coinbase.com/api-reference/combo-books/private-get_leg_prices" /><br />
        /// Endpoint:<br />
        /// POST /api/v2/private/get_leg_prices
        /// </para>
        /// </summary>
        /// <param name="legs">["<c>legs</c>"] Legs</param>
        /// <param name="price">["<c>price</c>"] Price</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<CoinbaseDerivativesComboLegPrices>> GetLegPricesAsync(
            CoinbaseDerivativesComboLegRequest[] legs,
            decimal price,
            CancellationToken ct = default);

        /// <summary>
        /// Get Margins
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.cdp.coinbase.com/api-reference/trading/private-get_margins" /><br />
        /// Endpoint:<br />
        /// POST /api/v2/private/get_margins
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>instrument_name</c>"] Symbol</param>
        /// <param name="quantity">["<c>amount</c>"] Quantity</param>
        /// <param name="price">["<c>price</c>"] Price</param>
        /// <param name="isolated">["<c>isolated</c>"] Isolated</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<CoinbaseDerivativesOrderMargins>> GetMarginsAsync(
            string symbol,
            decimal quantity,
            decimal price,
            bool? isolated = null,
            CancellationToken ct = default);

        /// <summary>
        /// Get Max Order Size
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.cdp.coinbase.com/api-reference/trading/private-get_max_order_size" /><br />
        /// Endpoint:<br />
        /// POST /api/v2/private/get_max_order_size
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>instrument_name</c>"] Symbol</param>
        /// <param name="subaccountId">["<c>subaccount_id</c>"] Subaccount Id</param>
        /// <param name="isolated">["<c>isolated</c>"] Isolated</param>
        /// <param name="leverage">["<c>leverage</c>"] Leverage</param>
        /// <param name="takerFeeRate">["<c>taker_fee_rate</c>"] Taker Fee Rate</param>
        /// <param name="price">["<c>price</c>"] Price</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<CoinbaseDerivativesMaxOrderQuantity>> GetMaxOrderSizeAsync(
            string symbol,
            long? subaccountId = null,
            bool? isolated = null,
            decimal? leverage = null,
            decimal? takerFeeRate = null,
            decimal? price = null,
            CancellationToken ct = default);

        /// <summary>
        /// Get Open Orders
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.cdp.coinbase.com/api-reference/trading/private-get_open_orders" /><br />
        /// Endpoint:<br />
        /// POST /api/v2/private/get_open_orders
        /// </para>
        /// </summary>
        /// <param name="subaccountId">["<c>subaccount_id</c>"] Subaccount Id</param>
        /// <param name="kind">["<c>kind</c>"] Kind</param>
        /// <param name="orderType">["<c>type</c>"] Order Type</param>
        /// <param name="includeIsolated">["<c>include_isolated</c>"] Include Isolated</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<CoinbaseDerivativesOrder[]>> GetOpenOrdersAsync(
            long? subaccountId = null,
            CoinbaseDerivativesSymbolKind? kind = null,
            CoinbaseDerivativesOpenOrderType? orderType = null,
            bool? includeIsolated = null,
            CancellationToken ct = default);

        /// <summary>
        /// Get Open Orders By Asset
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.cdp.coinbase.com/api-reference/trading/private-get_open_orders_by_currency" /><br />
        /// Endpoint:<br />
        /// POST /api/v2/private/get_open_orders_by_currency
        /// </para>
        /// </summary>
        /// <param name="asset">["<c>currency</c>"] Asset</param>
        /// <param name="kind">["<c>kind</c>"] Kind</param>
        /// <param name="orderType">["<c>type</c>"] Order Type</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<CoinbaseDerivativesOrder[]>> GetOpenOrdersByAssetAsync(
            string asset,
            CoinbaseDerivativesSymbolKind? kind = null,
            CoinbaseDerivativesOpenOrderType? orderType = null,
            CancellationToken ct = default);

        /// <summary>
        /// Get Open Orders By Symbol
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.cdp.coinbase.com/api-reference/trading/private-get_open_orders_by_instrument" /><br />
        /// Endpoint:<br />
        /// POST /api/v2/private/get_open_orders_by_instrument
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>instrument_name</c>"] Symbol</param>
        /// <param name="orderType">["<c>type</c>"] Order Type</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<CoinbaseDerivativesOrder[]>> GetOpenOrdersBySymbolAsync(
            string symbol,
            CoinbaseDerivativesOpenOrderType? orderType = null,
            CancellationToken ct = default);

        /// <summary>
        /// Get Open Orders By Label
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.cdp.coinbase.com/api-reference/trading/private-get_open_orders_by_label" /><br />
        /// Endpoint:<br />
        /// POST /api/v2/private/get_open_orders_by_label
        /// </para>
        /// </summary>
        /// <param name="asset">["<c>currency</c>"] Asset</param>
        /// <param name="label">["<c>label</c>"] Label</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<CoinbaseDerivativesOrder[]>> GetOpenOrdersByLabelAsync(
            string asset,
            string label,
            CancellationToken ct = default);

        /// <summary>
        /// Get Order History By Asset
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.cdp.coinbase.com/api-reference/trading/private-get_order_history_by_currency" /><br />
        /// Endpoint:<br />
        /// POST /api/v2/private/get_order_history_by_currency
        /// </para>
        /// </summary>
        /// <param name="asset">["<c>currency</c>"] Asset</param>
        /// <param name="subaccountId">["<c>subaccount_id</c>"] Subaccount Id</param>
        /// <param name="kind">["<c>kind</c>"] Kind</param>
        /// <param name="includeOld">["<c>include_old</c>"] Include Old</param>
        /// <param name="includeUnfilled">["<c>include_unfilled</c>"] Include Unfilled</param>
        /// <param name="withContinuation">["<c>with_continuation</c>"] With Continuation</param>
        /// <param name="continuation">["<c>continuation</c>"] Continuation</param>
        /// <param name="historical">["<c>historical</c>"] Historical</param>
        /// <param name="offset">["<c>offset</c>"] Offset</param>
        /// <param name="limit">["<c>count</c>"] Limit</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<CoinbaseDerivativesOrderHistory>> GetOrderHistoryByAssetAsync(
            string asset,
            long? subaccountId = null,
            CoinbaseDerivativesTradeSymbolKind? kind = null,
            bool? includeOld = null,
            bool? includeUnfilled = null,
            bool? withContinuation = null,
            string? continuation = null,
            bool? historical = null,
            int? offset = null,
            int? limit = null,
            CancellationToken ct = default);

        /// <summary>
        /// Get Order History
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.cdp.coinbase.com/api-reference/trading/private-get_order_history_by_instrument" /><br />
        /// Endpoint:<br />
        /// POST /api/v2/private/get_order_history_by_instrument
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>instrument_name</c>"] Symbol</param>
        /// <param name="includeOld">["<c>include_old</c>"] Include Old</param>
        /// <param name="includeUnfilled">["<c>include_unfilled</c>"] Include Unfilled</param>
        /// <param name="withContinuation">["<c>with_continuation</c>"] With Continuation</param>
        /// <param name="continuation">["<c>continuation</c>"] Continuation</param>
        /// <param name="historical">["<c>historical</c>"] Historical</param>
        /// <param name="offset">["<c>offset</c>"] Offset</param>
        /// <param name="limit">["<c>count</c>"] Limit</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<CoinbaseDerivativesOrderHistory>> GetOrderHistoryAsync(
            string symbol,
            bool? includeOld = null,
            bool? includeUnfilled = null,
            bool? withContinuation = null,
            string? continuation = null,
            bool? historical = null,
            int? offset = null,
            int? limit = null,
            CancellationToken ct = default);

        /// <summary>
        /// Get Order Margins
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.cdp.coinbase.com/api-reference/trading/private-get_order_margin_by_ids" /><br />
        /// Endpoint:<br />
        /// POST /api/v2/private/get_order_margin_by_ids
        /// </para>
        /// </summary>
        /// <param name="orderIds">["<c>ids</c>"] Order Ids</param>
        /// <param name="isolated">["<c>isolated</c>"] Isolated</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<CoinbaseDerivativesOrderMargin[]>> GetOrderMarginsAsync(
            string[] orderIds,
            bool? isolated = null,
            CancellationToken ct = default);

        /// <summary>
        /// Get Order
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.cdp.coinbase.com/api-reference/trading/private-get_order_state" /><br />
        /// Endpoint:<br />
        /// POST /api/v2/private/get_order_state
        /// </para>
        /// </summary>
        /// <param name="orderId">["<c>order_id</c>"] Order Id</param>
        /// <param name="isolated">["<c>isolated</c>"] Isolated</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<CoinbaseDerivativesOrder>> GetOrderAsync(
            string orderId,
            bool? isolated = null,
            CancellationToken ct = default);

        /// <summary>
        /// Get Orders By Label
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.cdp.coinbase.com/api-reference/trading/private-get_order_state_by_label" /><br />
        /// Endpoint:<br />
        /// POST /api/v2/private/get_order_state_by_label
        /// </para>
        /// </summary>
        /// <param name="asset">["<c>currency</c>"] Asset</param>
        /// <param name="label">["<c>label</c>"] Label</param>
        /// <param name="includeIsolated">["<c>include_isolated</c>"] Include Isolated</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<CoinbaseDerivativesOrder[]>> GetOrdersByLabelAsync(
            string asset,
            string label,
            bool? includeIsolated = null,
            CancellationToken ct = default);

        /// <summary>
        /// Get User Settlement History By Asset
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.cdp.coinbase.com/api-reference/trading/private-get_settlement_history_by_currency" /><br />
        /// Endpoint:<br />
        /// POST /api/v2/private/get_settlement_history_by_currency
        /// </para>
        /// </summary>
        /// <param name="asset">["<c>currency</c>"] Asset</param>
        /// <param name="subaccountId">["<c>subaccount_id</c>"] Subaccount Id</param>
        /// <param name="settlementType">["<c>type</c>"] Settlement Type</param>
        /// <param name="continuation">["<c>continuation</c>"] Continuation</param>
        /// <param name="startTime">["<c>search_start_timestamp</c>"] Start Time</param>
        /// <param name="limit">["<c>count</c>"] Limit</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<CoinbaseDerivativesSettlementPage>> GetUserSettlementHistoryByAssetAsync(
            string asset,
            long? subaccountId = null,
            CoinbaseDerivativesSettlementType? settlementType = null,
            string? continuation = null,
            DateTime? startTime = null,
            int? limit = null,
            CancellationToken ct = default);

        /// <summary>
        /// Get User Settlement History
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.cdp.coinbase.com/api-reference/trading/private-get_settlement_history_by_instrument" /><br />
        /// Endpoint:<br />
        /// POST /api/v2/private/get_settlement_history_by_instrument
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>instrument_name</c>"] Symbol</param>
        /// <param name="settlementType">["<c>type</c>"] Settlement Type</param>
        /// <param name="continuation">["<c>continuation</c>"] Continuation</param>
        /// <param name="startTime">["<c>search_start_timestamp</c>"] Start Time</param>
        /// <param name="limit">["<c>count</c>"] Limit</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<CoinbaseDerivativesSettlementPage>> GetUserSettlementHistoryAsync(
            string symbol,
            CoinbaseDerivativesSettlementType? settlementType = null,
            string? continuation = null,
            DateTime? startTime = null,
            int? limit = null,
            CancellationToken ct = default);

        /// <summary>
        /// Get Trigger Order History
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.cdp.coinbase.com/api-reference/trading/private-get_trigger_order_history" /><br />
        /// Endpoint:<br />
        /// POST /api/v2/private/get_trigger_order_history
        /// </para>
        /// </summary>
        /// <param name="asset">["<c>currency</c>"] Asset</param>
        /// <param name="symbol">["<c>instrument_name</c>"] Symbol</param>
        /// <param name="continuation">["<c>continuation</c>"] Continuation</param>
        /// <param name="limit">["<c>count</c>"] Limit</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<CoinbaseDerivativesTriggerOrderHistory>> GetTriggerOrderHistoryAsync(
            string asset,
            string? symbol = null,
            string? continuation = null,
            int? limit = null,
            CancellationToken ct = default);

        /// <summary>
        /// Get User Trades By Asset
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.cdp.coinbase.com/api-reference/trading/private-get_user_trades_by_currency" /><br />
        /// Endpoint:<br />
        /// POST /api/v2/private/get_user_trades_by_currency
        /// </para>
        /// </summary>
        /// <param name="asset">["<c>currency</c>"] Asset</param>
        /// <param name="startId">["<c>start_id</c>"] Start Id</param>
        /// <param name="endId">["<c>end_id</c>"] End Id</param>
        /// <param name="subaccountId">["<c>subaccount_id</c>"] Subaccount Id</param>
        /// <param name="kind">["<c>kind</c>"] Kind</param>
        /// <param name="sorting">["<c>sorting</c>"] Sorting</param>
        /// <param name="historical">["<c>historical</c>"] Historical</param>
        /// <param name="startTime">["<c>start_timestamp</c>"] Start Time</param>
        /// <param name="endTime">["<c>end_timestamp</c>"] End Time</param>
        /// <param name="limit">["<c>count</c>"] Limit</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<CoinbaseDerivativesUserTradePage>> GetUserTradesByAssetAsync(
            string asset,
            string? startId = null,
            string? endId = null,
            long? subaccountId = null,
            CoinbaseDerivativesTradeSymbolKind? kind = null,
            CoinbaseDerivativesSortOrder? sorting = null,
            bool? historical = null,
            DateTime? startTime = null,
            DateTime? endTime = null,
            int? limit = null,
            CancellationToken ct = default);

        /// <summary>
        /// Get User Trades By Asset And Time
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.cdp.coinbase.com/api-reference/trading/private-get_user_trades_by_currency_and_time" /><br />
        /// Endpoint:<br />
        /// POST /api/v2/private/get_user_trades_by_currency_and_time
        /// </para>
        /// </summary>
        /// <param name="asset">["<c>currency</c>"] Asset</param>
        /// <param name="startTime">["<c>start_timestamp</c>"] Start Time</param>
        /// <param name="endTime">["<c>end_timestamp</c>"] End Time</param>
        /// <param name="subaccountId">["<c>subaccount_id</c>"] Subaccount Id</param>
        /// <param name="kind">["<c>kind</c>"] Kind</param>
        /// <param name="sorting">["<c>sorting</c>"] Sorting</param>
        /// <param name="historical">["<c>historical</c>"] Historical</param>
        /// <param name="limit">["<c>count</c>"] Limit</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<CoinbaseDerivativesUserTradePage>> GetUserTradesByAssetAndTimeAsync(
            string asset,
            DateTime startTime,
            DateTime endTime,
            long? subaccountId = null,
            CoinbaseDerivativesTradeSymbolKind? kind = null,
            CoinbaseDerivativesSortOrder? sorting = null,
            bool? historical = null,
            int? limit = null,
            CancellationToken ct = default);

        /// <summary>
        /// Get User Trades
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.cdp.coinbase.com/api-reference/trading/private-get_user_trades_by_instrument" /><br />
        /// Endpoint:<br />
        /// POST /api/v2/private/get_user_trades_by_instrument
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>instrument_name</c>"] Symbol</param>
        /// <param name="startSequenceNumber">["<c>start_seq</c>"] Start Sequence Number</param>
        /// <param name="endSequenceNumber">["<c>end_seq</c>"] End Sequence Number</param>
        /// <param name="subaccountId">["<c>subaccount_id</c>"] Subaccount Id</param>
        /// <param name="historical">["<c>historical</c>"] Historical</param>
        /// <param name="sorting">["<c>sorting</c>"] Sorting</param>
        /// <param name="startTime">["<c>start_timestamp</c>"] Start Time</param>
        /// <param name="endTime">["<c>end_timestamp</c>"] End Time</param>
        /// <param name="limit">["<c>count</c>"] Limit</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<CoinbaseDerivativesUserTradePage>> GetUserTradesAsync(
            string symbol,
            long? startSequenceNumber = null,
            long? endSequenceNumber = null,
            long? subaccountId = null,
            bool? historical = null,
            CoinbaseDerivativesSortOrder? sorting = null,
            DateTime? startTime = null,
            DateTime? endTime = null,
            int? limit = null,
            CancellationToken ct = default);

        /// <summary>
        /// Get User Trades By Time
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.cdp.coinbase.com/api-reference/trading/private-get_user_trades_by_instrument_and_time" /><br />
        /// Endpoint:<br />
        /// POST /api/v2/private/get_user_trades_by_instrument_and_time
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>instrument_name</c>"] Symbol</param>
        /// <param name="startTime">["<c>start_timestamp</c>"] Start Time</param>
        /// <param name="endTime">["<c>end_timestamp</c>"] End Time</param>
        /// <param name="subaccountId">["<c>subaccount_id</c>"] Subaccount Id</param>
        /// <param name="sorting">["<c>sorting</c>"] Sorting</param>
        /// <param name="historical">["<c>historical</c>"] Historical</param>
        /// <param name="limit">["<c>count</c>"] Limit</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<CoinbaseDerivativesUserTradePage>> GetUserTradesByTimeAsync(
            string symbol,
            DateTime startTime,
            DateTime endTime,
            long? subaccountId = null,
            CoinbaseDerivativesSortOrder? sorting = null,
            bool? historical = null,
            int? limit = null,
            CancellationToken ct = default);

        /// <summary>
        /// Get User Trades By Order
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.cdp.coinbase.com/api-reference/trading/private-get_user_trades_by_order" /><br />
        /// Endpoint:<br />
        /// POST /api/v2/private/get_user_trades_by_order
        /// </para>
        /// </summary>
        /// <param name="orderId">["<c>order_id</c>"] Order Id</param>
        /// <param name="subaccountId">["<c>subaccount_id</c>"] Subaccount Id</param>
        /// <param name="sorting">["<c>sorting</c>"] Sorting</param>
        /// <param name="historical">["<c>historical</c>"] Historical</param>
        /// <param name="isolated">["<c>isolated</c>"] Isolated</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<CoinbaseDerivativesUserTrade[]>> GetUserTradesByOrderAsync(
            string orderId,
            long? subaccountId = null,
            CoinbaseDerivativesSortOrder? sorting = null,
            bool? historical = null,
            bool? isolated = null,
            CancellationToken ct = default);

        /// <summary>
        /// Place Sell Order
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.cdp.coinbase.com/api-reference/trading/private-sell" /><br />
        /// Endpoint:<br />
        /// POST /api/v2/private/sell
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
        Task<HttpResult<CoinbaseDerivativesOrderResult>> PlaceSellOrderAsync(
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
        /// Set Leverage
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.cdp.coinbase.com/api-reference/trading/private-set_leverage" /><br />
        /// Endpoint:<br />
        /// POST /api/v2/private/set_leverage
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>instrument_name</c>"] Symbol</param>
        /// <param name="leverage">["<c>leverage</c>"] Leverage</param>
        /// <param name="subaccountId">["<c>subaccount_id</c>"] Subaccount Id</param>
        /// <param name="isolated">["<c>isolated</c>"] Isolated</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<decimal?>> SetLeverageAsync(
            string symbol,
            decimal leverage,
            long? subaccountId = null,
            bool? isolated = null,
            CancellationToken ct = default);
    }
}
