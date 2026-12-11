using Coinbase.Net.Enums;
using Coinbase.Net.Objects.Models;
using CryptoExchange.Net.Objects;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Coinbase.Net.Interfaces.Clients.GlobalDerivativesApi
{
    /// <summary>
    /// Global Derivatives market and system data endpoints
    /// </summary>
    public interface ICoinbaseRestClientGlobalDerivativesApiExchangeData
    {
        /// <summary>
        /// Get Book Summaries By Asset
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.cdp.coinbase.com/api-reference/market-data/public-get_book_summary_by_currency" /><br />
        /// Endpoint:<br />
        /// POST /api/v2/public/get_book_summary_by_currency
        /// </para>
        /// </summary>
        /// <param name="asset">["<c>currency</c>"] Asset</param>
        /// <param name="kind">["<c>kind</c>"] Kind</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<CoinbaseDerivativesBookSummary[]>> GetBookSummariesByAssetAsync(
            string asset,
            CoinbaseDerivativesSymbolKind? kind = null,
            CancellationToken ct = default);

        /// <summary>
        /// Get Book Summaries
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.cdp.coinbase.com/api-reference/market-data/public-get_book_summary_by_instrument" /><br />
        /// Endpoint:<br />
        /// POST /api/v2/public/get_book_summary_by_instrument
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>instrument_name</c>"] Symbol</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<CoinbaseDerivativesBookSummary[]>> GetBookSummariesAsync(
            string symbol,
            CancellationToken ct = default);

        /// <summary>
        /// Get Combo Details
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.cdp.coinbase.com/api-reference/combo-books/public-get_combo_details" /><br />
        /// Endpoint:<br />
        /// POST /api/v2/public/get_combo_details
        /// </para>
        /// </summary>
        /// <param name="comboId">["<c>combo_id</c>"] Combo Id</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<CoinbaseDerivativesCombo>> GetComboDetailsAsync(
            string comboId,
            CancellationToken ct = default);

        /// <summary>
        /// Get Combo Ids
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.cdp.coinbase.com/api-reference/combo-books/public-get_combo_ids" /><br />
        /// Endpoint:<br />
        /// POST /api/v2/public/get_combo_ids
        /// </para>
        /// </summary>
        /// <param name="asset">["<c>currency</c>"] Asset</param>
        /// <param name="state">["<c>state</c>"] State</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<string[]>> GetComboIdsAsync(
            string asset,
            CoinbaseDerivativesComboStatus? state = null,
            CancellationToken ct = default);

        /// <summary>
        /// Get Combos
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.cdp.coinbase.com/api-reference/combo-books/public-get_combos" /><br />
        /// Endpoint:<br />
        /// POST /api/v2/public/get_combos
        /// </para>
        /// </summary>
        /// <param name="asset">["<c>currency</c>"] Asset</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<CoinbaseDerivativesCombo[]>> GetCombosAsync(
            string asset,
            CancellationToken ct = default);

        /// <summary>
        /// Get Contract Size
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.cdp.coinbase.com/api-reference/market-data/public-get_contract_size" /><br />
        /// Endpoint:<br />
        /// POST /api/v2/public/get_contract_size
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>instrument_name</c>"] Symbol</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<CoinbaseDerivativesContractSize>> GetContractSizeAsync(
            string symbol,
            CancellationToken ct = default);

        /// <summary>
        /// Get Assets
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.cdp.coinbase.com/api-reference/market-data/public-get_currencies" /><br />
        /// Endpoint:<br />
        /// POST /api/v2/public/get_currencies
        /// </para>
        /// </summary>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<CoinbaseDerivativesAsset[]>> GetAssetsAsync(
            CancellationToken ct = default);

        /// <summary>
        /// Get Delivery Prices
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.cdp.coinbase.com/api-reference/market-data/public-get_delivery_prices" /><br />
        /// Endpoint:<br />
        /// POST /api/v2/public/get_delivery_prices
        /// </para>
        /// </summary>
        /// <param name="indexName">["<c>index_name</c>"] Index Name</param>
        /// <param name="offset">["<c>offset</c>"] Offset</param>
        /// <param name="limit">["<c>count</c>"] Limit</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<CoinbaseDerivativesDeliveryPricePage>> GetDeliveryPricesAsync(
            string indexName,
            int? offset = null,
            int? limit = null,
            CancellationToken ct = default);

        /// <summary>
        /// Get Expirations
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.cdp.coinbase.com/api-reference/market-data/public-get_expirations" /><br />
        /// Endpoint:<br />
        /// POST /api/v2/public/get_expirations
        /// </para>
        /// </summary>
        /// <param name="asset">["<c>currency</c>"] Asset</param>
        /// <param name="kind">["<c>kind</c>"] Kind</param>
        /// <param name="assetPair">["<c>currency_pair</c>"] Asset Pair</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<CoinbaseDerivativesExpirations>> GetExpirationsAsync(
            string asset,
            CoinbaseDerivativesExpirationKind kind,
            string? assetPair = null,
            CancellationToken ct = default);

        /// <summary>
        /// Get Funding Chart Data
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.cdp.coinbase.com/api-reference/market-data/public-get_funding_chart_data" /><br />
        /// Endpoint:<br />
        /// POST /api/v2/public/get_funding_chart_data
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>instrument_name</c>"] Symbol</param>
        /// <param name="range">["<c>length</c>"] Range</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<CoinbaseDerivativesFundingChart>> GetFundingChartDataAsync(
            string symbol,
            CoinbaseDerivativesFundingChartRange range,
            CancellationToken ct = default);

        /// <summary>
        /// Get Funding Rate History
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.cdp.coinbase.com/api-reference/market-data/public-get_funding_rate_history" /><br />
        /// Endpoint:<br />
        /// POST /api/v2/public/get_funding_rate_history
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>instrument_name</c>"] Symbol</param>
        /// <param name="startTime">["<c>start_timestamp</c>"] Start Time</param>
        /// <param name="endTime">["<c>end_timestamp</c>"] End Time</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<CoinbaseDerivativesFundingRate[]>> GetFundingRateHistoryAsync(
            string symbol,
            DateTime startTime,
            DateTime endTime,
            CancellationToken ct = default);

        /// <summary>
        /// Get Funding Rate
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.cdp.coinbase.com/api-reference/market-data/public-get_funding_rate_value" /><br />
        /// Endpoint:<br />
        /// POST /api/v2/public/get_funding_rate_value
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>instrument_name</c>"] Symbol</param>
        /// <param name="startTime">["<c>start_timestamp</c>"] Start Time</param>
        /// <param name="endTime">["<c>end_timestamp</c>"] End Time</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<decimal>> GetFundingRateAsync(
            string symbol,
            DateTime startTime,
            DateTime endTime,
            CancellationToken ct = default);

        /// <summary>
        /// Get Historical Volatility
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.cdp.coinbase.com/api-reference/market-data/public-get_historical_volatility" /><br />
        /// Endpoint:<br />
        /// POST /api/v2/public/get_historical_volatility
        /// </para>
        /// </summary>
        /// <param name="asset">["<c>currency</c>"] Asset</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<CoinbaseDerivativesHistoricalVolatility[]>> GetHistoricalVolatilityAsync(
            string asset,
            CancellationToken ct = default);

        /// <summary>
        /// Get Index Chart Data
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.cdp.coinbase.com/api-reference/market-data/public-get_index_chart_data" /><br />
        /// Endpoint:<br />
        /// POST /api/v2/public/get_index_chart_data
        /// </para>
        /// </summary>
        /// <param name="indexName">["<c>index_name</c>"] Index Name</param>
        /// <param name="range">["<c>range</c>"] Range</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<CoinbaseDerivativesIndexPricePoint[]>> GetIndexChartDataAsync(
            string indexName,
            CoinbaseDerivativesIndexChartRange range,
            CancellationToken ct = default);

        /// <summary>
        /// Get Index Price
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.cdp.coinbase.com/api-reference/market-data/public-get_index_price" /><br />
        /// Endpoint:<br />
        /// POST /api/v2/public/get_index_price
        /// </para>
        /// </summary>
        /// <param name="indexName">["<c>index_name</c>"] Index Name</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<CoinbaseDerivativesIndexPrice>> GetIndexPriceAsync(
            string indexName,
            CancellationToken ct = default);

        /// <summary>
        /// Get index price names
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.cdp.coinbase.com/api-reference/market-data/public-get_index_price_names" /><br />
        /// Endpoint:<br />
        /// POST /api/v2/public/get_index_price_names
        /// </para>
        /// </summary>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<string[]>> GetIndexPriceNamesAsync(CancellationToken ct = default);

        /// <summary>
        /// Get index price names and combo availability
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.cdp.coinbase.com/api-reference/market-data/public-get_index_price_names" /><br />
        /// Endpoint:<br />
        /// POST /api/v2/public/get_index_price_names
        /// </para>
        /// </summary>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<CoinbaseDerivativesIndexPriceDetails[]>> GetIndexPriceDetailsAsync(CancellationToken ct = default);

        /// <summary>
        /// Get Symbol
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.cdp.coinbase.com/api-reference/market-data/public-get_instrument" /><br />
        /// Endpoint:<br />
        /// POST /api/v2/public/get_instrument
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>instrument_name</c>"] Symbol</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<CoinbaseDerivativesSymbol>> GetSymbolAsync(
            string symbol,
            CancellationToken ct = default);

        /// <summary>
        /// Get Symbols
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.cdp.coinbase.com/api-reference/market-data/public-get_instruments" /><br />
        /// Endpoint:<br />
        /// POST /api/v2/public/get_instruments
        /// </para>
        /// </summary>
        /// <param name="asset">["<c>currency</c>"] Asset</param>
        /// <param name="kind">["<c>kind</c>"] Kind</param>
        /// <param name="expired">["<c>expired</c>"] Expired</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<CoinbaseDerivativesSymbol[]>> GetSymbolsAsync(
            string asset,
            CoinbaseDerivativesSymbolKind? kind = null,
            bool? expired = null,
            CancellationToken ct = default);

        /// <summary>
        /// Get Settlement History By Asset
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.cdp.coinbase.com/api-reference/market-data/public-get_last_settlements_by_currency" /><br />
        /// Endpoint:<br />
        /// POST /api/v2/public/get_last_settlements_by_currency
        /// </para>
        /// </summary>
        /// <param name="asset">["<c>currency</c>"] Asset</param>
        /// <param name="settlementType">["<c>type</c>"] Settlement Type</param>
        /// <param name="continuation">["<c>continuation</c>"] Continuation</param>
        /// <param name="startTime">["<c>search_start_timestamp</c>"] Start Time</param>
        /// <param name="limit">["<c>count</c>"] Limit</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<CoinbaseDerivativesSettlementPage>> GetSettlementHistoryByAssetAsync(
            string asset,
            CoinbaseDerivativesSettlementType? settlementType = null,
            string? continuation = null,
            DateTime? startTime = null,
            int? limit = null,
            CancellationToken ct = default);

        /// <summary>
        /// Get Settlement History
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.cdp.coinbase.com/api-reference/market-data/public-get_last_settlements_by_instrument" /><br />
        /// Endpoint:<br />
        /// POST /api/v2/public/get_last_settlements_by_instrument
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>instrument_name</c>"] Symbol</param>
        /// <param name="settlementType">["<c>type</c>"] Settlement Type</param>
        /// <param name="continuation">["<c>continuation</c>"] Continuation</param>
        /// <param name="startTime">["<c>search_start_timestamp</c>"] Start Time</param>
        /// <param name="limit">["<c>count</c>"] Limit</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<CoinbaseDerivativesSettlementPage>> GetSettlementHistoryAsync(
            string symbol,
            CoinbaseDerivativesSettlementType? settlementType = null,
            string? continuation = null,
            DateTime? startTime = null,
            int? limit = null,
            CancellationToken ct = default);

        /// <summary>
        /// Get Trades By Asset
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.cdp.coinbase.com/api-reference/market-data/public-get_last_trades_by_currency" /><br />
        /// Endpoint:<br />
        /// POST /api/v2/public/get_last_trades_by_currency
        /// </para>
        /// </summary>
        /// <param name="asset">["<c>currency</c>"] Asset</param>
        /// <param name="startId">["<c>start_id</c>"] Start Id</param>
        /// <param name="endId">["<c>end_id</c>"] End Id</param>
        /// <param name="kind">["<c>kind</c>"] Kind</param>
        /// <param name="sorting">["<c>sorting</c>"] Sorting</param>
        /// <param name="startTime">["<c>start_timestamp</c>"] Start Time</param>
        /// <param name="endTime">["<c>end_timestamp</c>"] End Time</param>
        /// <param name="limit">["<c>count</c>"] Limit</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<CoinbaseDerivativesTradePage>> GetTradesByAssetAsync(
            string asset,
            string? startId = null,
            string? endId = null,
            CoinbaseDerivativesTradeSymbolKind? kind = null,
            CoinbaseDerivativesSortOrder? sorting = null,
            DateTime? startTime = null,
            DateTime? endTime = null,
            int? limit = null,
            CancellationToken ct = default);

        /// <summary>
        /// Get Trade History By Asset
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.cdp.coinbase.com/api-reference/market-data/public-get_last_trades_by_currency_and_time" /><br />
        /// Endpoint:<br />
        /// POST /api/v2/public/get_last_trades_by_currency_and_time
        /// </para>
        /// </summary>
        /// <param name="asset">["<c>currency</c>"] Asset</param>
        /// <param name="startTime">["<c>start_timestamp</c>"] Start Time</param>
        /// <param name="endTime">["<c>end_timestamp</c>"] End Time</param>
        /// <param name="kind">["<c>kind</c>"] Kind</param>
        /// <param name="sorting">["<c>sorting</c>"] Sorting</param>
        /// <param name="limit">["<c>count</c>"] Limit</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<CoinbaseDerivativesTradePage>> GetTradeHistoryByAssetAsync(
            string asset,
            DateTime startTime,
            DateTime endTime,
            CoinbaseDerivativesTradeSymbolKind? kind = null,
            CoinbaseDerivativesSortOrder? sorting = null,
            int? limit = null,
            CancellationToken ct = default);

        /// <summary>
        /// Get Trades
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.cdp.coinbase.com/api-reference/market-data/public-get_last_trades_by_instrument" /><br />
        /// Endpoint:<br />
        /// POST /api/v2/public/get_last_trades_by_instrument
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>instrument_name</c>"] Symbol</param>
        /// <param name="startSequenceNumber">["<c>start_seq</c>"] Start Sequence Number</param>
        /// <param name="endSequenceNumber">["<c>end_seq</c>"] End Sequence Number</param>
        /// <param name="sorting">["<c>sorting</c>"] Sorting</param>
        /// <param name="startTime">["<c>start_timestamp</c>"] Start Time</param>
        /// <param name="endTime">["<c>end_timestamp</c>"] End Time</param>
        /// <param name="limit">["<c>count</c>"] Limit</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<CoinbaseDerivativesTradePage>> GetTradesAsync(
            string symbol,
            long? startSequenceNumber = null,
            long? endSequenceNumber = null,
            CoinbaseDerivativesSortOrder? sorting = null,
            DateTime? startTime = null,
            DateTime? endTime = null,
            int? limit = null,
            CancellationToken ct = default);

        /// <summary>
        /// Get Trade History
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.cdp.coinbase.com/api-reference/market-data/public-get_last_trades_by_instrument_and_time" /><br />
        /// Endpoint:<br />
        /// POST /api/v2/public/get_last_trades_by_instrument_and_time
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>instrument_name</c>"] Symbol</param>
        /// <param name="startTime">["<c>start_timestamp</c>"] Start Time</param>
        /// <param name="endTime">["<c>end_timestamp</c>"] End Time</param>
        /// <param name="sorting">["<c>sorting</c>"] Sorting</param>
        /// <param name="limit">["<c>count</c>"] Limit</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<CoinbaseDerivativesTradePage>> GetTradeHistoryAsync(
            string symbol,
            DateTime startTime,
            DateTime endTime,
            CoinbaseDerivativesSortOrder? sorting = null,
            int? limit = null,
            CancellationToken ct = default);

        /// <summary>
        /// Get Mark Price History
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.cdp.coinbase.com/api-reference/market-data/public-get_mark_price_history" /><br />
        /// Endpoint:<br />
        /// POST /api/v2/public/get_mark_price_history
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>instrument_name</c>"] Symbol</param>
        /// <param name="startTime">["<c>start_timestamp</c>"] Start Time</param>
        /// <param name="endTime">["<c>end_timestamp</c>"] End Time</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<CoinbaseDerivativesIndexPricePoint[]>> GetMarkPriceHistoryAsync(
            string symbol,
            DateTime startTime,
            DateTime endTime,
            CancellationToken ct = default);

        /// <summary>
        /// Get Order Book
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.cdp.coinbase.com/api-reference/market-data/public-get_order_book" /><br />
        /// Endpoint:<br />
        /// POST /api/v2/public/get_order_book
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>instrument_name</c>"] Symbol</param>
        /// <param name="depth">["<c>depth</c>"] Depth</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<CoinbaseDerivativesOrderBook>> GetOrderBookAsync(
            string symbol,
            int? depth = null,
            CancellationToken ct = default);

        /// <summary>
        /// Get Order Book By Id
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.cdp.coinbase.com/api-reference/market-data/public-get_order_book_by_instrument_id" /><br />
        /// Endpoint:<br />
        /// POST /api/v2/public/get_order_book_by_instrument_id
        /// </para>
        /// </summary>
        /// <param name="symbolId">["<c>instrument_id</c>"] Symbol Id</param>
        /// <param name="depth">["<c>depth</c>"] Depth</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<CoinbaseDerivativesOrderBook>> GetOrderBookByIdAsync(
            long symbolId,
            int? depth = null,
            CancellationToken ct = default);

        /// <summary>
        /// Get Supported Index Names
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.cdp.coinbase.com/api-reference/market-data/public-get_supported_index_names" /><br />
        /// Endpoint:<br />
        /// POST /api/v2/public/get_supported_index_names
        /// </para>
        /// </summary>
        /// <param name="indexType">["<c>type</c>"] Index Type</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<string[]>> GetSupportedIndexNamesAsync(
            CoinbaseDerivativesIndexType? indexType = null,
            CancellationToken ct = default);

        /// <summary>
        /// Get Server Time
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.cdp.coinbase.com/api-reference/supporting/public-get_time" /><br />
        /// Endpoint:<br />
        /// POST /api/v2/public/get_time
        /// </para>
        /// </summary>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<DateTime>> GetServerTimeAsync(
            CancellationToken ct = default);

        /// <summary>
        /// Get Trade Quantities
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.cdp.coinbase.com/api-reference/market-data/public-get_trade_volumes" /><br />
        /// Endpoint:<br />
        /// POST /api/v2/public/get_trade_volumes
        /// </para>
        /// </summary>
        /// <param name="extended">["<c>extended</c>"] Extended</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<CoinbaseDerivativesTradeQuantities[]>> GetTradeQuantitiesAsync(
            bool? extended = null,
            CancellationToken ct = default);

        /// <summary>
        /// Get Kline Data
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.cdp.coinbase.com/api-reference/market-data/public-get_tradingview_chart_data" /><br />
        /// Endpoint:<br />
        /// GET /api/v2/public/get_tradingview_chart_data
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>instrument_name</c>"] Symbol</param>
        /// <param name="interval">["<c>resolution</c>"] Interval</param>
        /// <param name="startTime">["<c>start_timestamp</c>"] Start Time</param>
        /// <param name="endTime">["<c>end_timestamp</c>"] End Time</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<CoinbaseDerivativesKlineData>> GetKlineDataAsync(
            string symbol,
            CoinbaseDerivativesKlineInterval interval,
            DateTime startTime,
            DateTime endTime,
            CancellationToken ct = default);

        /// <summary>
        /// Get Volatility Index Data
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.cdp.coinbase.com/api-reference/market-data/public-get_volatility_index_data" /><br />
        /// Endpoint:<br />
        /// POST /api/v2/public/get_volatility_index_data
        /// </para>
        /// </summary>
        /// <param name="asset">["<c>currency</c>"] Asset</param>
        /// <param name="interval">["<c>resolution</c>"] Interval</param>
        /// <param name="startTime">["<c>start_timestamp</c>"] Start Time</param>
        /// <param name="endTime">["<c>end_timestamp</c>"] End Time</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<CoinbaseDerivativesVolatilityIndexData>> GetVolatilityIndexDataAsync(
            string asset,
            CoinbaseDerivativesVolatilityIndexInterval interval,
            DateTime startTime,
            DateTime endTime,
            CancellationToken ct = default);

        /// <summary>
        /// Get Server Status
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.cdp.coinbase.com/api-reference/supporting/public-status" /><br />
        /// Endpoint:<br />
        /// POST /api/v2/public/status
        /// </para>
        /// </summary>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<CoinbaseDerivativesServerStatus>> GetServerStatusAsync(
            CancellationToken ct = default);

        /// <summary>
        /// Test Connection
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.cdp.coinbase.com/api-reference/supporting/public-test" /><br />
        /// Endpoint:<br />
        /// POST /api/v2/public/test
        /// </para>
        /// </summary>
        /// <param name="expectedResult">["<c>expected_result</c>"] Expected Result</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<CoinbaseDerivativesServerVersion>> TestConnectionAsync(
            CoinbaseDerivativesTestResult? expectedResult = null,
            CancellationToken ct = default);

        /// <summary>
        /// Get Ticker
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.cdp.coinbase.com/api-reference/market-data/public-ticker" /><br />
        /// Endpoint:<br />
        /// POST /api/v2/public/ticker
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>instrument_name</c>"] Symbol</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<CoinbaseDerivativesTicker>> GetTickerAsync(
            string symbol,
            CancellationToken ct = default);

        /// <summary>
        /// Get Tickers By Asset
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.cdp.coinbase.com/api-reference/market-data/public-tickers_by_currency" /><br />
        /// Endpoint:<br />
        /// POST /api/v2/public/tickers_by_currency
        /// </para>
        /// </summary>
        /// <param name="asset">["<c>currency</c>"] Asset</param>
        /// <param name="kind">["<c>kind</c>"] Kind</param>
        /// <param name="depth">["<c>depth</c>"] Depth</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<CoinbaseDerivativesOrderBook[]>> GetTickersByAssetAsync(
            string asset,
            CoinbaseDerivativesTradeSymbolKind? kind = null,
            int? depth = null,
            CancellationToken ct = default);

        /// <summary>
        /// Get Tickers By Asset
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.cdp.coinbase.com/api-reference/market-data/public-tickers_by_currency" /><br />
        /// Endpoint:<br />
        /// POST /api/v2/public/tickers_by_currency
        /// </para>
        /// </summary>
        /// <param name="asset">["<c>currency</c>"] Asset</param>
        /// <param name="kinds">["<c>kind</c>"] Kinds</param>
        /// <param name="depth">["<c>depth</c>"] Depth</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<CoinbaseDerivativesOrderBook[]>> GetTickersByAssetAsync(
            string asset,
            CoinbaseDerivativesSymbolKind[] kinds,
            int? depth = null,
            CancellationToken ct = default);
    }
}
