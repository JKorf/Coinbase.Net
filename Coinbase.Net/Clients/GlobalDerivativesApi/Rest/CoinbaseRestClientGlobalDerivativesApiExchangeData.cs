using Coinbase.Net.Interfaces.Clients.GlobalDerivativesApi;
using Coinbase.Net.Enums;
using Coinbase.Net.Objects.Models;
using CryptoExchange.Net.Objects;
using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace Coinbase.Net.Clients.GlobalDerivativesApi
{
    /// <inheritdoc />
    internal class CoinbaseRestClientGlobalDerivativesApiExchangeData : ICoinbaseRestClientGlobalDerivativesApiExchangeData
    {
        private static readonly RequestDefinitionCache _definitions = new RequestDefinitionCache();
        private readonly CoinbaseRestClientGlobalDerivativesApi _baseClient;

        internal CoinbaseRestClientGlobalDerivativesApiExchangeData(CoinbaseRestClientGlobalDerivativesApi baseClient)
        {
            _baseClient = baseClient;
        }

        #region Get Book Summaries By Asset

        /// <inheritdoc />
        public async Task<HttpResult<CoinbaseDerivativesBookSummary[]>> GetBookSummariesByAssetAsync(
            string asset,
            CoinbaseDerivativesSymbolKind? kind = null,
            CancellationToken ct = default)
        {
            var parameters = new Parameters(ParameterSerializationSettings.Default);
            parameters.Add("currency", asset);
            parameters.Add("kind", kind);
            var request = _definitions.GetOrCreate(HttpMethod.Post, _baseClient.BaseAddress, CoinbaseRestClientGlobalDerivativesApi.ApiPath + "public/get_book_summary_by_currency");
            var result = await _baseClient.SendAsync<CoinbaseDerivativesBookSummary[]>(request, parameters, ct).ConfigureAwait(false);
            return result;
        }

        #endregion

        #region Get Book Summaries

        /// <inheritdoc />
        public async Task<HttpResult<CoinbaseDerivativesBookSummary[]>> GetBookSummariesAsync(
            string symbol,
            CancellationToken ct = default)
        {
            var parameters = new Parameters(ParameterSerializationSettings.Default);
            parameters.Add("instrument_name", symbol);
            var request = _definitions.GetOrCreate(HttpMethod.Post, _baseClient.BaseAddress, CoinbaseRestClientGlobalDerivativesApi.ApiPath + "public/get_book_summary_by_instrument");
            var result = await _baseClient.SendAsync<CoinbaseDerivativesBookSummary[]>(request, parameters, ct).ConfigureAwait(false);
            return result;
        }

        #endregion

        #region Get Combo Details

        /// <inheritdoc />
        public async Task<HttpResult<CoinbaseDerivativesCombo>> GetComboDetailsAsync(
            string comboId,
            CancellationToken ct = default)
        {
            var parameters = new Parameters(ParameterSerializationSettings.Default);
            parameters.Add("combo_id", comboId);
            var request = _definitions.GetOrCreate(HttpMethod.Post, _baseClient.BaseAddress, CoinbaseRestClientGlobalDerivativesApi.ApiPath + "public/get_combo_details");
            var result = await _baseClient.SendAsync<CoinbaseDerivativesCombo>(request, parameters, ct).ConfigureAwait(false);
            return result;
        }

        #endregion

        #region Get Combo Ids

        /// <inheritdoc />
        public async Task<HttpResult<string[]>> GetComboIdsAsync(
            string asset,
            CoinbaseDerivativesComboStatus? state = null,
            CancellationToken ct = default)
        {
            var parameters = new Parameters(ParameterSerializationSettings.Default);
            parameters.Add("currency", asset);
            parameters.Add("state", state);
            var request = _definitions.GetOrCreate(HttpMethod.Post, _baseClient.BaseAddress, CoinbaseRestClientGlobalDerivativesApi.ApiPath + "public/get_combo_ids");
            var result = await _baseClient.SendAsync<string[]>(request, parameters, ct).ConfigureAwait(false);
            return result;
        }

        #endregion

        #region Get Combos

        /// <inheritdoc />
        public async Task<HttpResult<CoinbaseDerivativesCombo[]>> GetCombosAsync(
            string asset,
            CancellationToken ct = default)
        {
            var parameters = new Parameters(ParameterSerializationSettings.Default);
            parameters.Add("currency", asset);
            var request = _definitions.GetOrCreate(HttpMethod.Post, _baseClient.BaseAddress, CoinbaseRestClientGlobalDerivativesApi.ApiPath + "public/get_combos");
            var result = await _baseClient.SendAsync<CoinbaseDerivativesCombo[]>(request, parameters, ct).ConfigureAwait(false);
            return result;
        }

        #endregion

        #region Get Contract Size

        /// <inheritdoc />
        public async Task<HttpResult<CoinbaseDerivativesContractSize>> GetContractSizeAsync(
            string symbol,
            CancellationToken ct = default)
        {
            var parameters = new Parameters(ParameterSerializationSettings.Default);
            parameters.Add("instrument_name", symbol);
            var request = _definitions.GetOrCreate(HttpMethod.Post, _baseClient.BaseAddress, CoinbaseRestClientGlobalDerivativesApi.ApiPath + "public/get_contract_size");
            var result = await _baseClient.SendAsync<CoinbaseDerivativesContractSize>(request, parameters, ct).ConfigureAwait(false);
            return result;
        }

        #endregion

        #region Get Assets

        /// <inheritdoc />
        public async Task<HttpResult<CoinbaseDerivativesAsset[]>> GetAssetsAsync(
            CancellationToken ct = default)
        {
            var parameters = new Parameters(ParameterSerializationSettings.Default);
            var request = _definitions.GetOrCreate(HttpMethod.Post, _baseClient.BaseAddress, CoinbaseRestClientGlobalDerivativesApi.ApiPath + "public/get_currencies");
            var result = await _baseClient.SendAsync<CoinbaseDerivativesAsset[]>(request, parameters, ct).ConfigureAwait(false);
            return result;
        }

        #endregion

        #region Get Delivery Prices

        /// <inheritdoc />
        public async Task<HttpResult<CoinbaseDerivativesDeliveryPricePage>> GetDeliveryPricesAsync(
            string indexName,
            int? offset = null,
            int? limit = null,
            CancellationToken ct = default)
        {
            var parameters = new Parameters(ParameterSerializationSettings.Default);
            parameters.Add("index_name", indexName);
            parameters.Add("offset", offset);
            parameters.Add("count", limit);
            var request = _definitions.GetOrCreate(HttpMethod.Post, _baseClient.BaseAddress, CoinbaseRestClientGlobalDerivativesApi.ApiPath + "public/get_delivery_prices");
            var result = await _baseClient.SendAsync<CoinbaseDerivativesDeliveryPricePage>(request, parameters, ct).ConfigureAwait(false);
            return result;
        }

        #endregion

        #region Get Expirations

        /// <inheritdoc />
        public async Task<HttpResult<CoinbaseDerivativesExpirations>> GetExpirationsAsync(
            string asset,
            CoinbaseDerivativesExpirationKind kind,
            string? assetPair = null,
            CancellationToken ct = default)
        {
            var parameters = new Parameters(ParameterSerializationSettings.Default);
            parameters.Add("currency", asset);
            parameters.Add("kind", kind);
            parameters.Add("currency_pair", assetPair);
            var request = _definitions.GetOrCreate(HttpMethod.Post, _baseClient.BaseAddress, CoinbaseRestClientGlobalDerivativesApi.ApiPath + "public/get_expirations");
            var result = await _baseClient.SendAsync<CoinbaseDerivativesExpirations>(request, parameters, ct).ConfigureAwait(false);
            return result;
        }

        #endregion

        #region Get Funding Chart Data

        /// <inheritdoc />
        public async Task<HttpResult<CoinbaseDerivativesFundingChart>> GetFundingChartDataAsync(
            string symbol,
            CoinbaseDerivativesFundingChartRange range,
            CancellationToken ct = default)
        {
            var parameters = new Parameters(ParameterSerializationSettings.Default);
            parameters.Add("instrument_name", symbol);
            parameters.Add("length", range);
            var request = _definitions.GetOrCreate(HttpMethod.Post, _baseClient.BaseAddress, CoinbaseRestClientGlobalDerivativesApi.ApiPath + "public/get_funding_chart_data");
            var result = await _baseClient.SendAsync<CoinbaseDerivativesFundingChart>(request, parameters, ct).ConfigureAwait(false);
            return result;
        }

        #endregion

        #region Get Funding Rate History

        /// <inheritdoc />
        public async Task<HttpResult<CoinbaseDerivativesFundingRate[]>> GetFundingRateHistoryAsync(
            string symbol,
            DateTime startTime,
            DateTime endTime,
            CancellationToken ct = default)
        {
            var parameters = new Parameters(ParameterSerializationSettings.Default);
            parameters.Add("instrument_name", symbol);
            parameters.Add("start_timestamp", startTime);
            parameters.Add("end_timestamp", endTime);
            var request = _definitions.GetOrCreate(HttpMethod.Post, _baseClient.BaseAddress, CoinbaseRestClientGlobalDerivativesApi.ApiPath + "public/get_funding_rate_history");
            var result = await _baseClient.SendAsync<CoinbaseDerivativesFundingRate[]>(request, parameters, ct).ConfigureAwait(false);
            return result;
        }

        #endregion

        #region Get Funding Rate

        /// <inheritdoc />
        public async Task<HttpResult<decimal>> GetFundingRateAsync(
            string symbol,
            DateTime startTime,
            DateTime endTime,
            CancellationToken ct = default)
        {
            var parameters = new Parameters(ParameterSerializationSettings.Default);
            parameters.Add("instrument_name", symbol);
            parameters.Add("start_timestamp", startTime);
            parameters.Add("end_timestamp", endTime);
            var request = _definitions.GetOrCreate(HttpMethod.Post, _baseClient.BaseAddress, CoinbaseRestClientGlobalDerivativesApi.ApiPath + "public/get_funding_rate_value");
            var result = await _baseClient.SendAsync<decimal>(request, parameters, ct).ConfigureAwait(false);
            return result;
        }

        #endregion

        #region Get Historical Volatility

        /// <inheritdoc />
        public async Task<HttpResult<CoinbaseDerivativesHistoricalVolatility[]>> GetHistoricalVolatilityAsync(
            string asset,
            CancellationToken ct = default)
        {
            var parameters = new Parameters(ParameterSerializationSettings.Default);
            parameters.Add("currency", asset);
            var request = _definitions.GetOrCreate(HttpMethod.Post, _baseClient.BaseAddress, CoinbaseRestClientGlobalDerivativesApi.ApiPath + "public/get_historical_volatility");
            var result = await _baseClient.SendAsync<CoinbaseDerivativesHistoricalVolatility[]>(request, parameters, ct).ConfigureAwait(false);
            return result;
        }

        #endregion

        #region Get Index Chart Data

        /// <inheritdoc />
        public async Task<HttpResult<CoinbaseDerivativesIndexPricePoint[]>> GetIndexChartDataAsync(
            string indexName,
            CoinbaseDerivativesIndexChartRange range,
            CancellationToken ct = default)
        {
            var parameters = new Parameters(ParameterSerializationSettings.Default);
            parameters.Add("index_name", indexName);
            parameters.Add("range", range);
            var request = _definitions.GetOrCreate(HttpMethod.Post, _baseClient.BaseAddress, CoinbaseRestClientGlobalDerivativesApi.ApiPath + "public/get_index_chart_data");
            var result = await _baseClient.SendAsync<CoinbaseDerivativesIndexPricePoint[]>(request, parameters, ct).ConfigureAwait(false);
            return result;
        }

        #endregion

        #region Get Index Price

        /// <inheritdoc />
        public async Task<HttpResult<CoinbaseDerivativesIndexPrice>> GetIndexPriceAsync(
            string indexName,
            CancellationToken ct = default)
        {
            var parameters = new Parameters(ParameterSerializationSettings.Default);
            parameters.Add("index_name", indexName);
            var request = _definitions.GetOrCreate(HttpMethod.Post, _baseClient.BaseAddress, CoinbaseRestClientGlobalDerivativesApi.ApiPath + "public/get_index_price");
            var result = await _baseClient.SendAsync<CoinbaseDerivativesIndexPrice>(request, parameters, ct).ConfigureAwait(false);
            return result;
        }

        #endregion

        #region Get Index Price Names

        /// <inheritdoc />
        public async Task<HttpResult<string[]>> GetIndexPriceNamesAsync(CancellationToken ct = default)
        {
            var parameters = new Parameters(ParameterSerializationSettings.Default);
            var request = _definitions.GetOrCreate(HttpMethod.Post, _baseClient.BaseAddress, CoinbaseRestClientGlobalDerivativesApi.ApiPath + "public/get_index_price_names");
            var result = await _baseClient.SendAsync<string[]>(request, parameters, ct).ConfigureAwait(false);
            return result;
        }

        #endregion

        #region Get Index Price Details

        /// <inheritdoc />
        public async Task<HttpResult<CoinbaseDerivativesIndexPriceDetails[]>> GetIndexPriceDetailsAsync(CancellationToken ct = default)
        {
            var parameters = new Parameters(ParameterSerializationSettings.Default);
            parameters.Add("extended", true);
            var request = _definitions.GetOrCreate(HttpMethod.Post, _baseClient.BaseAddress, CoinbaseRestClientGlobalDerivativesApi.ApiPath + "public/get_index_price_names");
            var result = await _baseClient.SendAsync<CoinbaseDerivativesIndexPriceDetails[]>(request, parameters, ct).ConfigureAwait(false);
            return result;
        }

        #endregion

        #region Get Symbol

        /// <inheritdoc />
        public async Task<HttpResult<CoinbaseDerivativesSymbol>> GetSymbolAsync(
            string symbol,
            CancellationToken ct = default)
        {
            var parameters = new Parameters(ParameterSerializationSettings.Default);
            parameters.Add("instrument_name", symbol);
            var request = _definitions.GetOrCreate(HttpMethod.Post, _baseClient.BaseAddress, CoinbaseRestClientGlobalDerivativesApi.ApiPath + "public/get_instrument");
            var result = await _baseClient.SendAsync<CoinbaseDerivativesSymbol>(request, parameters, ct).ConfigureAwait(false);
            return result;
        }

        #endregion

        #region Get Symbols

        /// <inheritdoc />
        public async Task<HttpResult<CoinbaseDerivativesSymbol[]>> GetSymbolsAsync(
            string asset,
            CoinbaseDerivativesSymbolKind? kind = null,
            bool? expired = null,
            CancellationToken ct = default)
        {
            var parameters = new Parameters(ParameterSerializationSettings.Default);
            parameters.Add("currency", asset);
            parameters.Add("kind", kind);
            parameters.Add("expired", expired);
            var request = _definitions.GetOrCreate(HttpMethod.Post, _baseClient.BaseAddress, CoinbaseRestClientGlobalDerivativesApi.ApiPath + "public/get_instruments");
            var result = await _baseClient.SendAsync<CoinbaseDerivativesSymbol[]>(request, parameters, ct).ConfigureAwait(false);
            return result;
        }

        #endregion

        #region Get Settlement History By Asset

        /// <inheritdoc />
        public async Task<HttpResult<CoinbaseDerivativesSettlementPage>> GetSettlementHistoryByAssetAsync(
            string asset,
            CoinbaseDerivativesSettlementType? settlementType = null,
            string? continuation = null,
            DateTime? startTime = null,
            int? limit = null,
            CancellationToken ct = default)
        {
            var parameters = new Parameters(ParameterSerializationSettings.Default);
            parameters.Add("currency", asset);
            parameters.Add("type", settlementType);
            parameters.Add("continuation", continuation);
            parameters.Add("search_start_timestamp", startTime);
            parameters.Add("count", limit);
            var request = _definitions.GetOrCreate(HttpMethod.Post, _baseClient.BaseAddress, CoinbaseRestClientGlobalDerivativesApi.ApiPath + "public/get_last_settlements_by_currency");
            var result = await _baseClient.SendAsync<CoinbaseDerivativesSettlementPage>(request, parameters, ct).ConfigureAwait(false);
            return result;
        }

        #endregion

        #region Get Settlement History

        /// <inheritdoc />
        public async Task<HttpResult<CoinbaseDerivativesSettlementPage>> GetSettlementHistoryAsync(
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
            var request = _definitions.GetOrCreate(HttpMethod.Post, _baseClient.BaseAddress, CoinbaseRestClientGlobalDerivativesApi.ApiPath + "public/get_last_settlements_by_instrument");
            var result = await _baseClient.SendAsync<CoinbaseDerivativesSettlementPage>(request, parameters, ct).ConfigureAwait(false);
            return result;
        }

        #endregion

        #region Get Trades By Asset

        /// <inheritdoc />
        public async Task<HttpResult<CoinbaseDerivativesTradePage>> GetTradesByAssetAsync(
            string asset,
            string? startId = null,
            string? endId = null,
            CoinbaseDerivativesTradeSymbolKind? kind = null,
            CoinbaseDerivativesSortOrder? sorting = null,
            DateTime? startTime = null,
            DateTime? endTime = null,
            int? limit = null,
            CancellationToken ct = default)
        {
            var parameters = new Parameters(ParameterSerializationSettings.Default);
            parameters.Add("currency", asset);
            parameters.Add("start_id", startId);
            parameters.Add("end_id", endId);
            parameters.Add("kind", kind);
            parameters.Add("sorting", sorting);
            parameters.Add("start_timestamp", startTime);
            parameters.Add("end_timestamp", endTime);
            parameters.Add("count", limit);
            var request = _definitions.GetOrCreate(HttpMethod.Post, _baseClient.BaseAddress, CoinbaseRestClientGlobalDerivativesApi.ApiPath + "public/get_last_trades_by_currency");
            var result = await _baseClient.SendAsync<CoinbaseDerivativesTradePage>(request, parameters, ct).ConfigureAwait(false);
            return result;
        }

        #endregion

        #region Get Trade History By Asset

        /// <inheritdoc />
        public async Task<HttpResult<CoinbaseDerivativesTradePage>> GetTradeHistoryByAssetAsync(
            string asset,
            DateTime startTime,
            DateTime endTime,
            CoinbaseDerivativesTradeSymbolKind? kind = null,
            CoinbaseDerivativesSortOrder? sorting = null,
            int? limit = null,
            CancellationToken ct = default)
        {
            var parameters = new Parameters(ParameterSerializationSettings.Default);
            parameters.Add("currency", asset);
            parameters.Add("start_timestamp", startTime);
            parameters.Add("end_timestamp", endTime);
            parameters.Add("kind", kind);
            parameters.Add("sorting", sorting);
            parameters.Add("count", limit);
            var request = _definitions.GetOrCreate(HttpMethod.Post, _baseClient.BaseAddress, CoinbaseRestClientGlobalDerivativesApi.ApiPath + "public/get_last_trades_by_currency_and_time");
            var result = await _baseClient.SendAsync<CoinbaseDerivativesTradePage>(request, parameters, ct).ConfigureAwait(false);
            return result;
        }

        #endregion

        #region Get Trades

        /// <inheritdoc />
        public async Task<HttpResult<CoinbaseDerivativesTradePage>> GetTradesAsync(
            string symbol,
            long? startSequenceNumber = null,
            long? endSequenceNumber = null,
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
            parameters.Add("sorting", sorting);
            parameters.Add("start_timestamp", startTime);
            parameters.Add("end_timestamp", endTime);
            parameters.Add("count", limit);
            var request = _definitions.GetOrCreate(HttpMethod.Post, _baseClient.BaseAddress, CoinbaseRestClientGlobalDerivativesApi.ApiPath + "public/get_last_trades_by_instrument");
            var result = await _baseClient.SendAsync<CoinbaseDerivativesTradePage>(request, parameters, ct).ConfigureAwait(false);
            return result;
        }

        #endregion

        #region Get Trade History

        /// <inheritdoc />
        public async Task<HttpResult<CoinbaseDerivativesTradePage>> GetTradeHistoryAsync(
            string symbol,
            DateTime startTime,
            DateTime endTime,
            CoinbaseDerivativesSortOrder? sorting = null,
            int? limit = null,
            CancellationToken ct = default)
        {
            var parameters = new Parameters(ParameterSerializationSettings.Default);
            parameters.Add("instrument_name", symbol);
            parameters.Add("start_timestamp", startTime);
            parameters.Add("end_timestamp", endTime);
            parameters.Add("sorting", sorting);
            parameters.Add("count", limit);
            var request = _definitions.GetOrCreate(HttpMethod.Post, _baseClient.BaseAddress, CoinbaseRestClientGlobalDerivativesApi.ApiPath + "public/get_last_trades_by_instrument_and_time");
            var result = await _baseClient.SendAsync<CoinbaseDerivativesTradePage>(request, parameters, ct).ConfigureAwait(false);
            return result;
        }

        #endregion

        #region Get Mark Price History

        /// <inheritdoc />
        public async Task<HttpResult<CoinbaseDerivativesIndexPricePoint[]>> GetMarkPriceHistoryAsync(
            string symbol,
            DateTime startTime,
            DateTime endTime,
            CancellationToken ct = default)
        {
            var parameters = new Parameters(ParameterSerializationSettings.Default);
            parameters.Add("instrument_name", symbol);
            parameters.Add("start_timestamp", startTime);
            parameters.Add("end_timestamp", endTime);
            var request = _definitions.GetOrCreate(HttpMethod.Post, _baseClient.BaseAddress, CoinbaseRestClientGlobalDerivativesApi.ApiPath + "public/get_mark_price_history");
            var result = await _baseClient.SendAsync<CoinbaseDerivativesIndexPricePoint[]>(request, parameters, ct).ConfigureAwait(false);
            return result;
        }

        #endregion

        #region Get Order Book

        /// <inheritdoc />
        public async Task<HttpResult<CoinbaseDerivativesOrderBook>> GetOrderBookAsync(
            string symbol,
            int? depth = null,
            CancellationToken ct = default)
        {
            var parameters = new Parameters(ParameterSerializationSettings.Default);
            parameters.Add("instrument_name", symbol);
            parameters.Add("depth", depth);
            var request = _definitions.GetOrCreate(HttpMethod.Post, _baseClient.BaseAddress, CoinbaseRestClientGlobalDerivativesApi.ApiPath + "public/get_order_book", CoinbaseExchange.RateLimiter.GlobalDerivativesTickerAndBook);
            var result = await _baseClient.SendAsync<CoinbaseDerivativesOrderBook>(request, parameters, ct).ConfigureAwait(false);
            return result;
        }

        #endregion

        #region Get Order Book By Id

        /// <inheritdoc />
        public async Task<HttpResult<CoinbaseDerivativesOrderBook>> GetOrderBookByIdAsync(
            long symbolId,
            int? depth = null,
            CancellationToken ct = default)
        {
            var parameters = new Parameters(ParameterSerializationSettings.Default);
            parameters.Add("instrument_id", symbolId);
            parameters.Add("depth", depth);
            var request = _definitions.GetOrCreate(HttpMethod.Post, _baseClient.BaseAddress, CoinbaseRestClientGlobalDerivativesApi.ApiPath + "public/get_order_book_by_instrument_id", CoinbaseExchange.RateLimiter.GlobalDerivativesTickerAndBook);
            var result = await _baseClient.SendAsync<CoinbaseDerivativesOrderBook>(request, parameters, ct).ConfigureAwait(false);
            return result;
        }

        #endregion

        #region Get Supported Index Names

        /// <inheritdoc />
        public async Task<HttpResult<string[]>> GetSupportedIndexNamesAsync(
            CoinbaseDerivativesIndexType? indexType = null,
            CancellationToken ct = default)
        {
            var parameters = new Parameters(ParameterSerializationSettings.Default);
            parameters.Add("type", indexType);
            var request = _definitions.GetOrCreate(HttpMethod.Post, _baseClient.BaseAddress, CoinbaseRestClientGlobalDerivativesApi.ApiPath + "public/get_supported_index_names");
            var result = await _baseClient.SendAsync<string[]>(request, parameters, ct).ConfigureAwait(false);
            return result;
        }

        #endregion

        #region Get Server Time

        /// <inheritdoc />
        public async Task<HttpResult<DateTime>> GetServerTimeAsync(
            CancellationToken ct = default)
        {
            var parameters = new Parameters(ParameterSerializationSettings.Default);
            var request = _definitions.GetOrCreate(HttpMethod.Post, _baseClient.BaseAddress, CoinbaseRestClientGlobalDerivativesApi.ApiPath + "public/get_time");
            var result = await _baseClient.SendAsync<DateTime>(request, parameters, ct).ConfigureAwait(false);
            return result;
        }

        #endregion

        #region Get Trade Quantities

        /// <inheritdoc />
        public async Task<HttpResult<CoinbaseDerivativesTradeQuantities[]>> GetTradeQuantitiesAsync(
            bool? extended = null,
            CancellationToken ct = default)
        {
            var parameters = new Parameters(ParameterSerializationSettings.Default);
            parameters.Add("extended", extended);
            var request = _definitions.GetOrCreate(HttpMethod.Post, _baseClient.BaseAddress, CoinbaseRestClientGlobalDerivativesApi.ApiPath + "public/get_trade_volumes");
            var result = await _baseClient.SendAsync<CoinbaseDerivativesTradeQuantities[]>(request, parameters, ct).ConfigureAwait(false);
            return result;
        }

        #endregion

        #region Get Kline Data

        /// <inheritdoc />
        public async Task<HttpResult<CoinbaseDerivativesKlineData>> GetKlineDataAsync(
            string symbol,
            CoinbaseDerivativesKlineInterval interval,
            DateTime startTime,
            DateTime endTime,
            CancellationToken ct = default)
        {
            var parameters = new Parameters(ParameterSerializationSettings.Default);
            parameters.Add("instrument_name", symbol);
            parameters.Add("resolution", interval);
            parameters.Add("start_timestamp", startTime);
            parameters.Add("end_timestamp", endTime);
            var request = _definitions.GetOrCreate(HttpMethod.Get, _baseClient.BaseAddress, CoinbaseRestClientGlobalDerivativesApi.ApiPath + "public/get_tradingview_chart_data");
            var result = await _baseClient.SendAsync<CoinbaseDerivativesKlineData>(request, parameters, ct).ConfigureAwait(false);
            return result;
        }

        #endregion

        #region Get Volatility Index Data

        /// <inheritdoc />
        public async Task<HttpResult<CoinbaseDerivativesVolatilityIndexData>> GetVolatilityIndexDataAsync(
            string asset,
            CoinbaseDerivativesVolatilityIndexInterval interval,
            DateTime startTime,
            DateTime endTime,
            CancellationToken ct = default)
        {
            var parameters = new Parameters(ParameterSerializationSettings.Default);
            parameters.Add("currency", asset);
            parameters.Add("resolution", interval);
            parameters.Add("start_timestamp", startTime);
            parameters.Add("end_timestamp", endTime);
            var request = _definitions.GetOrCreate(HttpMethod.Post, _baseClient.BaseAddress, CoinbaseRestClientGlobalDerivativesApi.ApiPath + "public/get_volatility_index_data");
            var result = await _baseClient.SendAsync<CoinbaseDerivativesVolatilityIndexData>(request, parameters, ct).ConfigureAwait(false);
            return result;
        }

        #endregion

        #region Get Server Status

        /// <inheritdoc />
        public async Task<HttpResult<CoinbaseDerivativesServerStatus>> GetServerStatusAsync(
            CancellationToken ct = default)
        {
            var parameters = new Parameters(ParameterSerializationSettings.Default);
            var request = _definitions.GetOrCreate(HttpMethod.Post, _baseClient.BaseAddress, CoinbaseRestClientGlobalDerivativesApi.ApiPath + "public/status");
            var result = await _baseClient.SendAsync<CoinbaseDerivativesServerStatus>(request, parameters, ct).ConfigureAwait(false);
            return result;
        }

        #endregion

        #region Test Connection

        /// <inheritdoc />
        public async Task<HttpResult<CoinbaseDerivativesServerVersion>> TestConnectionAsync(
            CoinbaseDerivativesTestResult? expectedResult = null,
            CancellationToken ct = default)
        {
            var parameters = new Parameters(ParameterSerializationSettings.Default);
            parameters.Add("expected_result", expectedResult);
            var request = _definitions.GetOrCreate(HttpMethod.Post, _baseClient.BaseAddress, CoinbaseRestClientGlobalDerivativesApi.ApiPath + "public/test");
            var result = await _baseClient.SendAsync<CoinbaseDerivativesServerVersion>(request, parameters, ct).ConfigureAwait(false);
            return result;
        }

        #endregion

        #region Get Ticker

        /// <inheritdoc />
        public async Task<HttpResult<CoinbaseDerivativesTicker>> GetTickerAsync(
            string symbol,
            CancellationToken ct = default)
        {
            var parameters = new Parameters(ParameterSerializationSettings.Default);
            parameters.Add("instrument_name", symbol);
            var request = _definitions.GetOrCreate(HttpMethod.Post, _baseClient.BaseAddress, CoinbaseRestClientGlobalDerivativesApi.ApiPath + "public/ticker", CoinbaseExchange.RateLimiter.GlobalDerivativesTickerAndBook);
            var result = await _baseClient.SendAsync<CoinbaseDerivativesTicker>(request, parameters, ct).ConfigureAwait(false);
            return result;
        }

        #endregion

        #region Get Tickers By Asset

        /// <inheritdoc />
        public async Task<HttpResult<CoinbaseDerivativesOrderBook[]>> GetTickersByAssetAsync(
            string asset,
            CoinbaseDerivativesTradeSymbolKind? kind = null,
            int? depth = null,
            CancellationToken ct = default)
        {
            var parameters = new Parameters(ParameterSerializationSettings.Default);
            parameters.Add("currency", asset);
            parameters.Add("kind", kind);
            parameters.Add("depth", depth);
            var request = _definitions.GetOrCreate(HttpMethod.Post, _baseClient.BaseAddress, CoinbaseRestClientGlobalDerivativesApi.ApiPath + "public/tickers_by_currency");
            var result = await _baseClient.SendAsync<CoinbaseDerivativesOrderBook[]>(request, parameters, ct).ConfigureAwait(false);
            return result;
        }

        #endregion

        #region Get Tickers By Asset

        /// <inheritdoc />
        public async Task<HttpResult<CoinbaseDerivativesOrderBook[]>> GetTickersByAssetAsync(
            string asset,
            CoinbaseDerivativesSymbolKind[] kinds,
            int? depth = null,
            CancellationToken ct = default)
        {
            var parameters = new Parameters(ParameterSerializationSettings.Default);
            parameters.Add("currency", asset);
            parameters.AddArray("kind", kinds);
            parameters.Add("depth", depth);
            var request = _definitions.GetOrCreate(HttpMethod.Post, _baseClient.BaseAddress, CoinbaseRestClientGlobalDerivativesApi.ApiPath + "public/tickers_by_currency");
            var result = await _baseClient.SendAsync<CoinbaseDerivativesOrderBook[]>(request, parameters, ct).ConfigureAwait(false);
            return result;
        }

        #endregion
    }
}
