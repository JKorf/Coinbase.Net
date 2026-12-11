using System;
using Coinbase.Net.Interfaces.Clients.GlobalDerivativesApi;
using Coinbase.Net.Enums;
using Coinbase.Net.Objects.Models;
using CryptoExchange.Net.Objects;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace Coinbase.Net.Clients.GlobalDerivativesApi
{
    /// <inheritdoc />
    internal class CoinbaseRestClientGlobalDerivativesApiTrading : ICoinbaseRestClientGlobalDerivativesApiTrading
    {
        private static readonly RequestDefinitionCache _definitions = new RequestDefinitionCache();
        private readonly CoinbaseRestClientGlobalDerivativesApi _baseClient;

        internal CoinbaseRestClientGlobalDerivativesApiTrading(CoinbaseRestClientGlobalDerivativesApi baseClient)
        {
            _baseClient = baseClient;
        }

        #region Get Position

        /// <inheritdoc />
        public async Task<HttpResult<CoinbaseDerivativesPosition>> GetPositionAsync(
            string symbol,
            bool? includeIsolated = null,
            CancellationToken ct = default)
        {
            var parameters = new Parameters(ParameterSerializationSettings.Default);
            parameters.Add("instrument_name", symbol);
            parameters.Add("include_isolated", includeIsolated);
            var request = _definitions.GetOrCreate(HttpMethod.Post, _baseClient.BaseAddress, CoinbaseRestClientGlobalDerivativesApi.ApiPath + "private/get_position");
            var result = await _baseClient.SendAsync<CoinbaseDerivativesPosition>(request, parameters, ct).ConfigureAwait(false);
            return result;
        }

        #endregion

        #region Get Positions

        /// <inheritdoc />
        public async Task<HttpResult<CoinbaseDerivativesPosition[]>> GetPositionsAsync(
            string? asset = null,
            CoinbaseDerivativesInstrumentKind? kind = null,
            long? subaccountId = null,
            bool? includeIsolated = null,
            CancellationToken ct = default)
        {
            var parameters = new Parameters(ParameterSerializationSettings.Default);
            parameters.Add("currency", asset);
            parameters.Add("kind", kind);
            parameters.Add("subaccount_id", subaccountId);
            parameters.Add("include_isolated", includeIsolated);
            var request = _definitions.GetOrCreate(HttpMethod.Post, _baseClient.BaseAddress, CoinbaseRestClientGlobalDerivativesApi.ApiPath + "private/get_positions");
            var result = await _baseClient.SendAsync<CoinbaseDerivativesPosition[]>(request, parameters, ct).ConfigureAwait(false);
            return result;
        }

        #endregion

        #region Place Buy Order

        /// <inheritdoc />
        public async Task<HttpResult<CoinbaseDerivativesOrderResult>> PlaceBuyOrderAsync(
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
            var request = _definitions.GetOrCreate(HttpMethod.Post, _baseClient.BaseAddress, CoinbaseRestClientGlobalDerivativesApi.ApiPath + "private/buy");
            var result = await _baseClient.SendAsync<CoinbaseDerivativesOrderResult>(request, parameters, ct).ConfigureAwait(false);
            return result;
        }

        #endregion

        #region Cancel Order

        /// <inheritdoc />
        public async Task<HttpResult<CoinbaseDerivativesOrder>> CancelOrderAsync(
            string orderId,
            bool? isolated = null,
            CancellationToken ct = default)
        {
            var parameters = new Parameters(ParameterSerializationSettings.Default);
            parameters.Add("order_id", orderId);
            parameters.Add("isolated", isolated);
            var request = _definitions.GetOrCreate(HttpMethod.Post, _baseClient.BaseAddress, CoinbaseRestClientGlobalDerivativesApi.ApiPath + "private/cancel");
            var result = await _baseClient.SendAsync<CoinbaseDerivativesOrder>(request, parameters, ct).ConfigureAwait(false);
            return result;
        }

        #endregion

        #region Cancel All Orders

        /// <inheritdoc />
        public async Task<HttpResult<CoinbaseDerivativesCancelResult>> CancelAllOrdersAsync(
            bool? detailed = null,
            bool? freezeQuotes = null,
            bool? includeIsolated = null,
            CancellationToken ct = default)
        {
            var parameters = new Parameters(ParameterSerializationSettings.Default);
            parameters.Add("detailed", detailed);
            parameters.Add("freeze_quotes", freezeQuotes);
            parameters.Add("include_isolated", includeIsolated);
            var request = _definitions.GetOrCreate(HttpMethod.Post, _baseClient.BaseAddress, CoinbaseRestClientGlobalDerivativesApi.ApiPath + "private/cancel_all");
            var result = await _baseClient.SendAsync<CoinbaseDerivativesCancelResult>(request, parameters, ct).ConfigureAwait(false);
            return result;
        }

        #endregion

        #region Cancel All Orders By Asset

        /// <inheritdoc />
        public async Task<HttpResult<CoinbaseDerivativesCancelResult>> CancelAllOrdersByAssetAsync(
            string asset,
            CoinbaseDerivativesTradeSymbolKind? kind = null,
            CoinbaseDerivativesCancelOrderType? orderType = null,
            bool? detailed = null,
            bool? freezeQuotes = null,
            bool? includeIsolated = null,
            CancellationToken ct = default)
        {
            var parameters = new Parameters(ParameterSerializationSettings.Default);
            parameters.Add("currency", asset);
            parameters.Add("kind", kind);
            parameters.Add("type", orderType);
            parameters.Add("detailed", detailed);
            parameters.Add("freeze_quotes", freezeQuotes);
            parameters.Add("include_isolated", includeIsolated);
            var request = _definitions.GetOrCreate(HttpMethod.Post, _baseClient.BaseAddress, CoinbaseRestClientGlobalDerivativesApi.ApiPath + "private/cancel_all_by_currency");
            var result = await _baseClient.SendAsync<CoinbaseDerivativesCancelResult>(request, parameters, ct).ConfigureAwait(false);
            return result;
        }

        #endregion

        #region Cancel All Orders By Asset Pair

        /// <inheritdoc />
        public async Task<HttpResult<CoinbaseDerivativesCancelResult>> CancelAllOrdersByAssetPairAsync(
            string assetPair,
            CoinbaseDerivativesTradeSymbolKind? kind = null,
            CoinbaseDerivativesCancelOrderType? orderType = null,
            bool? detailed = null,
            bool? freezeQuotes = null,
            CancellationToken ct = default)
        {
            var parameters = new Parameters(ParameterSerializationSettings.Default);
            parameters.Add("currency_pair", assetPair);
            parameters.Add("kind", kind);
            parameters.Add("type", orderType);
            parameters.Add("detailed", detailed);
            parameters.Add("freeze_quotes", freezeQuotes);
            var request = _definitions.GetOrCreate(HttpMethod.Post, _baseClient.BaseAddress, CoinbaseRestClientGlobalDerivativesApi.ApiPath + "private/cancel_all_by_currency_pair");
            var result = await _baseClient.SendAsync<CoinbaseDerivativesCancelResult>(request, parameters, ct).ConfigureAwait(false);
            return result;
        }

        #endregion

        #region Cancel All Orders By Symbol

        /// <inheritdoc />
        public async Task<HttpResult<CoinbaseDerivativesCancelResult>> CancelAllOrdersBySymbolAsync(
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
            var request = _definitions.GetOrCreate(HttpMethod.Post, _baseClient.BaseAddress, CoinbaseRestClientGlobalDerivativesApi.ApiPath + "private/cancel_all_by_instrument");
            var result = await _baseClient.SendAsync<CoinbaseDerivativesCancelResult>(request, parameters, ct).ConfigureAwait(false);
            return result;
        }

        #endregion

        #region Cancel All Orders By Kind Or Type

        /// <inheritdoc />
        public async Task<HttpResult<CoinbaseDerivativesCancelResult>> CancelAllOrdersByKindOrTypeAsync(
            string asset,
            CoinbaseDerivativesTradeSymbolKind? kind = null,
            CoinbaseDerivativesCancelOrderType? orderType = null,
            bool? detailed = null,
            bool? freezeQuotes = null,
            CancellationToken ct = default)
        {
            var parameters = new Parameters(ParameterSerializationSettings.Default);
            parameters.Add("currency", asset);
            parameters.Add("kind", kind);
            parameters.Add("type", orderType);
            parameters.Add("detailed", detailed);
            parameters.Add("freeze_quotes", freezeQuotes);
            var request = _definitions.GetOrCreate(HttpMethod.Post, _baseClient.BaseAddress, CoinbaseRestClientGlobalDerivativesApi.ApiPath + "private/cancel_all_by_kind_or_type");
            var result = await _baseClient.SendAsync<CoinbaseDerivativesCancelResult>(request, parameters, ct).ConfigureAwait(false);
            return result;
        }

        #endregion

        #region Cancel All Orders By Kind Or Type

        /// <inheritdoc />
        public async Task<HttpResult<CoinbaseDerivativesCancelResult>> CancelAllOrdersByKindOrTypeAsync(
            string[] assets,
            CoinbaseDerivativesTradeSymbolKind? kind = null,
            CoinbaseDerivativesCancelOrderType? orderType = null,
            bool? detailed = null,
            bool? freezeQuotes = null,
            CancellationToken ct = default)
        {
            var parameters = new Parameters(ParameterSerializationSettings.Default);
            parameters.AddArray("currency", assets);
            parameters.Add("kind", kind);
            parameters.Add("type", orderType);
            parameters.Add("detailed", detailed);
            parameters.Add("freeze_quotes", freezeQuotes);
            var request = _definitions.GetOrCreate(HttpMethod.Post, _baseClient.BaseAddress, CoinbaseRestClientGlobalDerivativesApi.ApiPath + "private/cancel_all_by_kind_or_type");
            var result = await _baseClient.SendAsync<CoinbaseDerivativesCancelResult>(request, parameters, ct).ConfigureAwait(false);
            return result;
        }

        #endregion

        #region Cancel Orders By Label

        /// <inheritdoc />
        public async Task<HttpResult<int>> CancelOrdersByLabelAsync(
            string label,
            string? asset = null,
            bool? includeIsolated = null,
            CancellationToken ct = default)
        {
            var parameters = new Parameters(ParameterSerializationSettings.Default);
            parameters.Add("label", label);
            parameters.Add("currency", asset);
            parameters.Add("include_isolated", includeIsolated);
            var request = _definitions.GetOrCreate(HttpMethod.Post, _baseClient.BaseAddress, CoinbaseRestClientGlobalDerivativesApi.ApiPath + "private/cancel_by_label");
            var result = await _baseClient.SendAsync<int>(request, parameters, ct).ConfigureAwait(false);
            return result;
        }

        #endregion

        #region Close Position

        /// <inheritdoc />
        public async Task<HttpResult<CoinbaseDerivativesOrderResult>> ClosePositionAsync(
            string symbol,
            CoinbaseDerivativesClosePositionOrderType orderType,
            decimal? price = null,
            bool? isolated = null,
            CancellationToken ct = default)
        {
            var parameters = new Parameters(ParameterSerializationSettings.Default);
            parameters.Add("instrument_name", symbol);
            parameters.Add("type", orderType);
            parameters.Add("price", price);
            parameters.Add("isolated", isolated);
            var request = _definitions.GetOrCreate(HttpMethod.Post, _baseClient.BaseAddress, CoinbaseRestClientGlobalDerivativesApi.ApiPath + "private/close_position");
            var result = await _baseClient.SendAsync<CoinbaseDerivativesOrderResult>(request, parameters, ct).ConfigureAwait(false);
            return result;
        }

        #endregion

        #region Create Combo

        /// <inheritdoc />
        public async Task<HttpResult<CoinbaseDerivativesCombo>> CreateComboAsync(
            CoinbaseDerivativesComboTrade[] trades,
            CancellationToken ct = default)
        {
            var parameters = new Parameters(ParameterSerializationSettings.Default);
            parameters.AddArray("trades", trades);
            var request = _definitions.GetOrCreate(HttpMethod.Post, _baseClient.BaseAddress, CoinbaseRestClientGlobalDerivativesApi.ApiPath + "private/create_combo");
            var result = await _baseClient.SendAsync<CoinbaseDerivativesCombo>(request, parameters, ct).ConfigureAwait(false);
            return result;
        }

        #endregion

        #region Edit Order

        /// <inheritdoc />
        public async Task<HttpResult<CoinbaseDerivativesOrderResult>> EditOrderAsync(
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
            var request = _definitions.GetOrCreate(HttpMethod.Post, _baseClient.BaseAddress, CoinbaseRestClientGlobalDerivativesApi.ApiPath + "private/edit");
            var result = await _baseClient.SendAsync<CoinbaseDerivativesOrderResult>(request, parameters, ct).ConfigureAwait(false);
            return result;
        }

        #endregion

        #region Edit Order By Label

        /// <inheritdoc />
        public async Task<HttpResult<CoinbaseDerivativesOrderResult>> EditOrderByLabelAsync(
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
            CancellationToken ct = default)
        {
            var parameters = new Parameters(ParameterSerializationSettings.Default);
            parameters.Add("instrument_name", symbol);
            parameters.Add("label", label);
            parameters.Add("amount", quantity);
            parameters.Add("contracts", contractQuantity);
            parameters.Add("price", price);
            parameters.Add("post_only", postOnly);
            parameters.Add("reduce_only", reduceOnly);
            parameters.Add("reject_post_only", rejectPostOnly);
            parameters.Add("advanced", advancedPriceType);
            parameters.Add("trigger_price", triggerPrice);
            parameters.Add("mmp", mmp);
            parameters.Add("valid_until", validUntil);
            parameters.Add("isolated", isolated);
            parameters.Add("allocated_margin", allocatedMargin);
            var request = _definitions.GetOrCreate(HttpMethod.Post, _baseClient.BaseAddress, CoinbaseRestClientGlobalDerivativesApi.ApiPath + "private/edit_by_label");
            var result = await _baseClient.SendAsync<CoinbaseDerivativesOrderResult>(request, parameters, ct).ConfigureAwait(false);
            return result;
        }

        #endregion

        #region Get Leg Prices

        /// <inheritdoc />
        public async Task<HttpResult<CoinbaseDerivativesComboLegPrices>> GetLegPricesAsync(
            CoinbaseDerivativesComboLegRequest[] legs,
            decimal price,
            CancellationToken ct = default)
        {
            var parameters = new Parameters(ParameterSerializationSettings.Default);
            parameters.AddArray("legs", legs);
            parameters.Add("price", price);
            var request = _definitions.GetOrCreate(HttpMethod.Post, _baseClient.BaseAddress, CoinbaseRestClientGlobalDerivativesApi.ApiPath + "private/get_leg_prices");
            var result = await _baseClient.SendAsync<CoinbaseDerivativesComboLegPrices>(request, parameters, ct).ConfigureAwait(false);
            return result;
        }

        #endregion

        #region Get Margins

        /// <inheritdoc />
        public async Task<HttpResult<CoinbaseDerivativesOrderMargins>> GetMarginsAsync(
            string symbol,
            decimal quantity,
            decimal price,
            bool? isolated = null,
            CancellationToken ct = default)
        {
            var parameters = new Parameters(ParameterSerializationSettings.Default);
            parameters.Add("instrument_name", symbol);
            parameters.Add("amount", quantity);
            parameters.Add("price", price);
            parameters.Add("isolated", isolated);
            var request = _definitions.GetOrCreate(HttpMethod.Post, _baseClient.BaseAddress, CoinbaseRestClientGlobalDerivativesApi.ApiPath + "private/get_margins");
            var result = await _baseClient.SendAsync<CoinbaseDerivativesOrderMargins>(request, parameters, ct).ConfigureAwait(false);
            return result;
        }

        #endregion

        #region Get Max Order Size

        /// <inheritdoc />
        public async Task<HttpResult<CoinbaseDerivativesMaxOrderQuantity>> GetMaxOrderSizeAsync(
            string symbol,
            long? subaccountId = null,
            bool? isolated = null,
            decimal? leverage = null,
            decimal? takerFeeRate = null,
            decimal? price = null,
            CancellationToken ct = default)
        {
            var parameters = new Parameters(ParameterSerializationSettings.Default);
            parameters.Add("instrument_name", symbol);
            parameters.Add("subaccount_id", subaccountId);
            parameters.Add("isolated", isolated);
            parameters.Add("leverage", leverage);
            parameters.Add("taker_fee_rate", takerFeeRate);
            parameters.Add("price", price);
            var request = _definitions.GetOrCreate(HttpMethod.Post, _baseClient.BaseAddress, CoinbaseRestClientGlobalDerivativesApi.ApiPath + "private/get_max_order_size");
            var result = await _baseClient.SendAsync<CoinbaseDerivativesMaxOrderQuantity>(request, parameters, ct).ConfigureAwait(false);
            return result;
        }

        #endregion

        #region Get Open Orders

        /// <inheritdoc />
        public async Task<HttpResult<CoinbaseDerivativesOrder[]>> GetOpenOrdersAsync(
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
            var request = _definitions.GetOrCreate(HttpMethod.Post, _baseClient.BaseAddress, CoinbaseRestClientGlobalDerivativesApi.ApiPath + "private/get_open_orders");
            var result = await _baseClient.SendAsync<CoinbaseDerivativesOrder[]>(request, parameters, ct).ConfigureAwait(false);
            return result;
        }

        #endregion

        #region Get Open Orders By Asset

        /// <inheritdoc />
        public async Task<HttpResult<CoinbaseDerivativesOrder[]>> GetOpenOrdersByAssetAsync(
            string asset,
            CoinbaseDerivativesSymbolKind? kind = null,
            CoinbaseDerivativesOpenOrderType? orderType = null,
            CancellationToken ct = default)
        {
            var parameters = new Parameters(ParameterSerializationSettings.Default);
            parameters.Add("currency", asset);
            parameters.Add("kind", kind);
            parameters.Add("type", orderType);
            var request = _definitions.GetOrCreate(HttpMethod.Post, _baseClient.BaseAddress, CoinbaseRestClientGlobalDerivativesApi.ApiPath + "private/get_open_orders_by_currency");
            var result = await _baseClient.SendAsync<CoinbaseDerivativesOrder[]>(request, parameters, ct).ConfigureAwait(false);
            return result;
        }

        #endregion

        #region Get Open Orders By Symbol

        /// <inheritdoc />
        public async Task<HttpResult<CoinbaseDerivativesOrder[]>> GetOpenOrdersBySymbolAsync(
            string symbol,
            CoinbaseDerivativesOpenOrderType? orderType = null,
            CancellationToken ct = default)
        {
            var parameters = new Parameters(ParameterSerializationSettings.Default);
            parameters.Add("instrument_name", symbol);
            parameters.Add("type", orderType);
            var request = _definitions.GetOrCreate(HttpMethod.Post, _baseClient.BaseAddress, CoinbaseRestClientGlobalDerivativesApi.ApiPath + "private/get_open_orders_by_instrument");
            var result = await _baseClient.SendAsync<CoinbaseDerivativesOrder[]>(request, parameters, ct).ConfigureAwait(false);
            return result;
        }

        #endregion

        #region Get Open Orders By Label

        /// <inheritdoc />
        public async Task<HttpResult<CoinbaseDerivativesOrder[]>> GetOpenOrdersByLabelAsync(
            string asset,
            string label,
            CancellationToken ct = default)
        {
            var parameters = new Parameters(ParameterSerializationSettings.Default);
            parameters.Add("currency", asset);
            parameters.Add("label", label);
            var request = _definitions.GetOrCreate(HttpMethod.Post, _baseClient.BaseAddress, CoinbaseRestClientGlobalDerivativesApi.ApiPath + "private/get_open_orders_by_label");
            var result = await _baseClient.SendAsync<CoinbaseDerivativesOrder[]>(request, parameters, ct).ConfigureAwait(false);
            return result;
        }

        #endregion

        #region Get Order History By Asset

        /// <inheritdoc />
        public async Task<HttpResult<CoinbaseDerivativesOrderHistory>> GetOrderHistoryByAssetAsync(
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
            CancellationToken ct = default)
        {
            var parameters = new Parameters(ParameterSerializationSettings.Default);
            parameters.Add("currency", asset);
            parameters.Add("subaccount_id", subaccountId);
            parameters.Add("kind", kind);
            parameters.Add("include_old", includeOld);
            parameters.Add("include_unfilled", includeUnfilled);
            parameters.Add("with_continuation", withContinuation);
            parameters.Add("continuation", continuation);
            parameters.Add("historical", historical);
            parameters.Add("offset", offset);
            parameters.Add("count", limit);
            var request = _definitions.GetOrCreate(HttpMethod.Post, _baseClient.BaseAddress, CoinbaseRestClientGlobalDerivativesApi.ApiPath + "private/get_order_history_by_currency");
            var result = await _baseClient.SendAsync<CoinbaseDerivativesOrderHistory>(request, parameters, ct).ConfigureAwait(false);
            return result;
        }

        #endregion

        #region Get Order History

        /// <inheritdoc />
        public async Task<HttpResult<CoinbaseDerivativesOrderHistory>> GetOrderHistoryAsync(
            string symbol,
            bool? includeOld = null,
            bool? includeUnfilled = null,
            bool? withContinuation = null,
            string? continuation = null,
            bool? historical = null,
            int? offset = null,
            int? limit = null,
            CancellationToken ct = default)
        {
            var parameters = new Parameters(ParameterSerializationSettings.Default);
            parameters.Add("instrument_name", symbol);
            parameters.Add("include_old", includeOld);
            parameters.Add("include_unfilled", includeUnfilled);
            parameters.Add("with_continuation", withContinuation);
            parameters.Add("continuation", continuation);
            parameters.Add("historical", historical);
            parameters.Add("offset", offset);
            parameters.Add("count", limit);
            var request = _definitions.GetOrCreate(HttpMethod.Post, _baseClient.BaseAddress, CoinbaseRestClientGlobalDerivativesApi.ApiPath + "private/get_order_history_by_instrument");
            var result = await _baseClient.SendAsync<CoinbaseDerivativesOrderHistory>(request, parameters, ct).ConfigureAwait(false);
            return result;
        }

        #endregion

        #region Get Order Margins

        /// <inheritdoc />
        public async Task<HttpResult<CoinbaseDerivativesOrderMargin[]>> GetOrderMarginsAsync(
            string[] orderIds,
            bool? isolated = null,
            CancellationToken ct = default)
        {
            var parameters = new Parameters(ParameterSerializationSettings.Default);
            parameters.AddArray("ids", orderIds);
            parameters.Add("isolated", isolated);
            var request = _definitions.GetOrCreate(HttpMethod.Post, _baseClient.BaseAddress, CoinbaseRestClientGlobalDerivativesApi.ApiPath + "private/get_order_margin_by_ids");
            var result = await _baseClient.SendAsync<CoinbaseDerivativesOrderMargin[]>(request, parameters, ct).ConfigureAwait(false);
            return result;
        }

        #endregion

        #region Get Order

        /// <inheritdoc />
        public async Task<HttpResult<CoinbaseDerivativesOrder>> GetOrderAsync(
            string orderId,
            bool? isolated = null,
            CancellationToken ct = default)
        {
            var parameters = new Parameters(ParameterSerializationSettings.Default);
            parameters.Add("order_id", orderId);
            parameters.Add("isolated", isolated);
            var request = _definitions.GetOrCreate(HttpMethod.Post, _baseClient.BaseAddress, CoinbaseRestClientGlobalDerivativesApi.ApiPath + "private/get_order_state");
            var result = await _baseClient.SendAsync<CoinbaseDerivativesOrder>(request, parameters, ct).ConfigureAwait(false);
            return result;
        }

        #endregion

        #region Get Orders By Label

        /// <inheritdoc />
        public async Task<HttpResult<CoinbaseDerivativesOrder[]>> GetOrdersByLabelAsync(
            string asset,
            string label,
            bool? includeIsolated = null,
            CancellationToken ct = default)
        {
            var parameters = new Parameters(ParameterSerializationSettings.Default);
            parameters.Add("currency", asset);
            parameters.Add("label", label);
            parameters.Add("include_isolated", includeIsolated);
            var request = _definitions.GetOrCreate(HttpMethod.Post, _baseClient.BaseAddress, CoinbaseRestClientGlobalDerivativesApi.ApiPath + "private/get_order_state_by_label");
            var result = await _baseClient.SendAsync<CoinbaseDerivativesOrder[]>(request, parameters, ct).ConfigureAwait(false);
            return result;
        }

        #endregion

        #region Get User Settlement History By Asset

        /// <inheritdoc />
        public async Task<HttpResult<CoinbaseDerivativesSettlementPage>> GetUserSettlementHistoryByAssetAsync(
            string asset,
            long? subaccountId = null,
            CoinbaseDerivativesSettlementType? settlementType = null,
            string? continuation = null,
            DateTime? startTime = null,
            int? limit = null,
            CancellationToken ct = default)
        {
            var parameters = new Parameters(ParameterSerializationSettings.Default);
            parameters.Add("currency", asset);
            parameters.Add("subaccount_id", subaccountId);
            parameters.Add("type", settlementType);
            parameters.Add("continuation", continuation);
            parameters.Add("search_start_timestamp", startTime);
            parameters.Add("count", limit);
            var request = _definitions.GetOrCreate(HttpMethod.Post, _baseClient.BaseAddress, CoinbaseRestClientGlobalDerivativesApi.ApiPath + "private/get_settlement_history_by_currency");
            var result = await _baseClient.SendAsync<CoinbaseDerivativesSettlementPage>(request, parameters, ct).ConfigureAwait(false);
            return result;
        }

        #endregion

        #region Get User Settlement History

        /// <inheritdoc />
        public async Task<HttpResult<CoinbaseDerivativesSettlementPage>> GetUserSettlementHistoryAsync(
            string symbol,
            CoinbaseDerivativesSettlementType? settlementType = null,
            string? continuation = null,
            DateTime? startTime = null,
            int? limit = null,
            CancellationToken ct = default)
        {
            var parameters = new Parameters(ParameterSerializationSettings.Default);
            parameters.Add("instrument_name", symbol);
            parameters.Add("type", settlementType);
            parameters.Add("continuation", continuation);
            parameters.Add("search_start_timestamp", startTime);
            parameters.Add("count", limit);
            var request = _definitions.GetOrCreate(HttpMethod.Post, _baseClient.BaseAddress, CoinbaseRestClientGlobalDerivativesApi.ApiPath + "private/get_settlement_history_by_instrument");
            var result = await _baseClient.SendAsync<CoinbaseDerivativesSettlementPage>(request, parameters, ct).ConfigureAwait(false);
            return result;
        }

        #endregion

        #region Get Trigger Order History

        /// <inheritdoc />
        public async Task<HttpResult<CoinbaseDerivativesTriggerOrderHistory>> GetTriggerOrderHistoryAsync(
            string asset,
            string? symbol = null,
            string? continuation = null,
            int? limit = null,
            CancellationToken ct = default)
        {
            var parameters = new Parameters(ParameterSerializationSettings.Default);
            parameters.Add("currency", asset);
            parameters.Add("instrument_name", symbol);
            parameters.Add("continuation", continuation);
            parameters.Add("count", limit);
            var request = _definitions.GetOrCreate(HttpMethod.Post, _baseClient.BaseAddress, CoinbaseRestClientGlobalDerivativesApi.ApiPath + "private/get_trigger_order_history");
            var result = await _baseClient.SendAsync<CoinbaseDerivativesTriggerOrderHistory>(request, parameters, ct).ConfigureAwait(false);
            return result;
        }

        #endregion

        #region Get User Trades By Asset

        /// <inheritdoc />
        public async Task<HttpResult<CoinbaseDerivativesUserTradePage>> GetUserTradesByAssetAsync(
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
            CancellationToken ct = default)
        {
            var parameters = new Parameters(ParameterSerializationSettings.Default);
            parameters.Add("currency", asset);
            parameters.Add("start_id", startId);
            parameters.Add("end_id", endId);
            parameters.Add("subaccount_id", subaccountId);
            parameters.Add("kind", kind);
            parameters.Add("sorting", sorting);
            parameters.Add("historical", historical);
            parameters.Add("start_timestamp", startTime);
            parameters.Add("end_timestamp", endTime);
            parameters.Add("count", limit);
            var request = _definitions.GetOrCreate(HttpMethod.Post, _baseClient.BaseAddress, CoinbaseRestClientGlobalDerivativesApi.ApiPath + "private/get_user_trades_by_currency");
            var result = await _baseClient.SendAsync<CoinbaseDerivativesUserTradePage>(request, parameters, ct).ConfigureAwait(false);
            return result;
        }

        #endregion

        #region Get User Trades By Asset And Time

        /// <inheritdoc />
        public async Task<HttpResult<CoinbaseDerivativesUserTradePage>> GetUserTradesByAssetAndTimeAsync(
            string asset,
            DateTime startTime,
            DateTime endTime,
            long? subaccountId = null,
            CoinbaseDerivativesTradeSymbolKind? kind = null,
            CoinbaseDerivativesSortOrder? sorting = null,
            bool? historical = null,
            int? limit = null,
            CancellationToken ct = default)
        {
            var parameters = new Parameters(ParameterSerializationSettings.Default);
            parameters.Add("currency", asset);
            parameters.Add("start_timestamp", startTime);
            parameters.Add("end_timestamp", endTime);
            parameters.Add("subaccount_id", subaccountId);
            parameters.Add("kind", kind);
            parameters.Add("sorting", sorting);
            parameters.Add("historical", historical);
            parameters.Add("count", limit);
            var request = _definitions.GetOrCreate(HttpMethod.Post, _baseClient.BaseAddress, CoinbaseRestClientGlobalDerivativesApi.ApiPath + "private/get_user_trades_by_currency_and_time");
            var result = await _baseClient.SendAsync<CoinbaseDerivativesUserTradePage>(request, parameters, ct).ConfigureAwait(false);
            return result;
        }

        #endregion

        #region Get User Trades

        /// <inheritdoc />
        public async Task<HttpResult<CoinbaseDerivativesUserTradePage>> GetUserTradesAsync(
            string symbol,
            long? startSequenceNumber = null,
            long? endSequenceNumber = null,
            long? subaccountId = null,
            bool? historical = null,
            CoinbaseDerivativesSortOrder? sorting = null,
            DateTime? startTime = null,
            DateTime? endTime = null,
            int? limit = null,
            CancellationToken ct = default)
        {
            var parameters = new Parameters(ParameterSerializationSettings.Default);
            parameters.Add("instrument_name", symbol);
            parameters.Add("start_seq", startSequenceNumber);
            parameters.Add("end_seq", endSequenceNumber);
            parameters.Add("subaccount_id", subaccountId);
            parameters.Add("historical", historical);
            parameters.Add("sorting", sorting);
            parameters.Add("start_timestamp", startTime);
            parameters.Add("end_timestamp", endTime);
            parameters.Add("count", limit);
            var request = _definitions.GetOrCreate(HttpMethod.Post, _baseClient.BaseAddress, CoinbaseRestClientGlobalDerivativesApi.ApiPath + "private/get_user_trades_by_instrument");
            var result = await _baseClient.SendAsync<CoinbaseDerivativesUserTradePage>(request, parameters, ct).ConfigureAwait(false);
            return result;
        }

        #endregion

        #region Get User Trades By Time

        /// <inheritdoc />
        public async Task<HttpResult<CoinbaseDerivativesUserTradePage>> GetUserTradesByTimeAsync(
            string symbol,
            DateTime startTime,
            DateTime endTime,
            long? subaccountId = null,
            CoinbaseDerivativesSortOrder? sorting = null,
            bool? historical = null,
            int? limit = null,
            CancellationToken ct = default)
        {
            var parameters = new Parameters(ParameterSerializationSettings.Default);
            parameters.Add("instrument_name", symbol);
            parameters.Add("start_timestamp", startTime);
            parameters.Add("end_timestamp", endTime);
            parameters.Add("subaccount_id", subaccountId);
            parameters.Add("sorting", sorting);
            parameters.Add("historical", historical);
            parameters.Add("count", limit);
            var request = _definitions.GetOrCreate(HttpMethod.Post, _baseClient.BaseAddress, CoinbaseRestClientGlobalDerivativesApi.ApiPath + "private/get_user_trades_by_instrument_and_time");
            var result = await _baseClient.SendAsync<CoinbaseDerivativesUserTradePage>(request, parameters, ct).ConfigureAwait(false);
            return result;
        }

        #endregion

        #region Get User Trades By Order

        /// <inheritdoc />
        public async Task<HttpResult<CoinbaseDerivativesUserTrade[]>> GetUserTradesByOrderAsync(
            string orderId,
            long? subaccountId = null,
            CoinbaseDerivativesSortOrder? sorting = null,
            bool? historical = null,
            bool? isolated = null,
            CancellationToken ct = default)
        {
            var parameters = new Parameters(ParameterSerializationSettings.Default);
            parameters.Add("order_id", orderId);
            parameters.Add("subaccount_id", subaccountId);
            parameters.Add("sorting", sorting);
            parameters.Add("historical", historical);
            parameters.Add("isolated", isolated);
            var request = _definitions.GetOrCreate(HttpMethod.Post, _baseClient.BaseAddress, CoinbaseRestClientGlobalDerivativesApi.ApiPath + "private/get_user_trades_by_order");
            var result = await _baseClient.SendAsync<CoinbaseDerivativesUserTrade[]>(request, parameters, ct).ConfigureAwait(false);
            return result;
        }

        #endregion

        #region Place Sell Order

        /// <inheritdoc />
        public async Task<HttpResult<CoinbaseDerivativesOrderResult>> PlaceSellOrderAsync(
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
            var request = _definitions.GetOrCreate(HttpMethod.Post, _baseClient.BaseAddress, CoinbaseRestClientGlobalDerivativesApi.ApiPath + "private/sell");
            var result = await _baseClient.SendAsync<CoinbaseDerivativesOrderResult>(request, parameters, ct).ConfigureAwait(false);
            return result;
        }

        #endregion

        #region Set Leverage

        /// <inheritdoc />
        public async Task<HttpResult<decimal?>> SetLeverageAsync(
            string symbol,
            decimal leverage,
            long? subaccountId = null,
            bool? isolated = null,
            CancellationToken ct = default)
        {
            var parameters = new Parameters(ParameterSerializationSettings.Default);
            parameters.Add("instrument_name", symbol);
            parameters.Add("leverage", leverage);
            parameters.Add("subaccount_id", subaccountId);
            parameters.Add("isolated", isolated);
            var request = _definitions.GetOrCreate(HttpMethod.Post, _baseClient.BaseAddress, CoinbaseRestClientGlobalDerivativesApi.ApiPath + "private/set_leverage");
            var result = await _baseClient.SendAsync<decimal?>(request, parameters, ct).ConfigureAwait(false);
            return result;
        }

        #endregion
    }
}
