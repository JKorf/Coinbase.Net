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
    /// Global Derivatives ExchangeData subscriptions
    /// </summary>
    public interface ICoinbaseSocketClientGlobalDerivativesApiExchangeData
    {
        /// <summary>
        /// Subscribe to ticker updates
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.cdp.coinbase.com/api-reference/coinbase-deribit-app-api/websocket/market-data/tickerinstrument_nameinterval" /><br />
        /// Endpoint:<br />
        /// WSS ticker.{symbol}.{interval}
        /// </para>
        /// </summary>
        /// <param name="symbol">The symbol</param>
        /// <param name="onMessage">The update handler</param>
        /// <param name="interval">The update interval</param>
        /// <param name="ct">The cancellation token</param>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToTickerUpdatesAsync(
            string symbol,
            Action<DataEvent<CoinbaseDerivativesTicker>> onMessage,
            CoinbaseDerivativesTickerUpdateInterval interval = CoinbaseDerivativesTickerUpdateInterval.HundredMilliseconds,
            CancellationToken ct = default);

        /// <summary>
        /// Subscribe to best bid and ask updates
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.cdp.coinbase.com/api-reference/coinbase-deribit-app-api/websocket/market-data/quoteinstrument_name" /><br />
        /// Endpoint:<br />
        /// WSS quote.{symbol}
        /// </para>
        /// </summary>
        /// <param name="symbol">The symbol</param>
        /// <param name="onMessage">The update handler</param>
        /// <param name="ct">The cancellation token</param>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToQuoteUpdatesAsync(
            string symbol,
            Action<DataEvent<CoinbaseDerivativesQuote>> onMessage,
            CancellationToken ct = default);

        /// <summary>
        /// Subscribe to order book snapshots and changes
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.cdp.coinbase.com/api-reference/coinbase-deribit-app-api/websocket/orderbook/bookinstrument_nameinterval" /><br />
        /// Endpoint:<br />
        /// WSS book.{symbol}.{interval}
        /// </para>
        /// </summary>
        /// <param name="symbol">The symbol</param>
        /// <param name="onMessage">The update handler</param>
        /// <param name="interval">The update interval</param>
        /// <param name="ct">The cancellation token</param>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToOrderBookUpdatesAsync(
            string symbol,
            Action<DataEvent<CoinbaseDerivativesOrderBookUpdate>> onMessage,
            CoinbaseDerivativesTickerUpdateInterval interval = CoinbaseDerivativesTickerUpdateInterval.HundredMilliseconds,
            CancellationToken ct = default);

        /// <summary>
        /// Subscribe to public trades for a symbol
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.cdp.coinbase.com/api-reference/coinbase-deribit-app-api/websocket/trades/tradesinstrument_nameinterval" /><br />
        /// Endpoint:<br />
        /// WSS trades.{symbol}.{interval}
        /// </para>
        /// </summary>
        /// <param name="symbol">The symbol</param>
        /// <param name="onMessage">The update handler</param>
        /// <param name="interval">The update interval</param>
        /// <param name="ct">The cancellation token</param>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToTradeUpdatesAsync(
            string symbol,
            Action<DataEvent<CoinbaseDerivativesPublicTrade[]>> onMessage,
            CoinbaseDerivativesTickerUpdateInterval interval = CoinbaseDerivativesTickerUpdateInterval.HundredMilliseconds,
            CancellationToken ct = default);

        /// <summary>
        /// Subscribe to public trades for an instrument kind and asset
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.cdp.coinbase.com/api-reference/coinbase-deribit-app-api/websocket/trades/tradeskindcurrencyinterval" /><br />
        /// Endpoint:<br />
        /// WSS trades.{kind}.{asset}.{interval}
        /// </para>
        /// </summary>
        /// <param name="kind">The instrument kind</param>
        /// <param name="asset">The asset filter or any for all assets</param>
        /// <param name="onMessage">The update handler</param>
        /// <param name="interval">The update interval</param>
        /// <param name="ct">The cancellation token</param>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToTradeUpdatesByAssetAsync(
            CoinbaseDerivativesSymbolKind kind,
            string asset,
            Action<DataEvent<CoinbaseDerivativesPublicTrade[]>> onMessage,
            CoinbaseDerivativesTickerUpdateInterval interval = CoinbaseDerivativesTickerUpdateInterval.HundredMilliseconds,
            CancellationToken ct = default);

        /// <summary>
        /// Subscribe to candlestick updates
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.cdp.coinbase.com/api-reference/coinbase-deribit-app-api/websocket/market-data/charttradesinstrument_nameresolution" /><br />
        /// Endpoint:<br />
        /// WSS chart.trades.{symbol}.{resolution}
        /// </para>
        /// </summary>
        /// <param name="symbol">The symbol</param>
        /// <param name="resolution">The candlestick interval</param>
        /// <param name="onMessage">The update handler</param>
        /// <param name="ct">The cancellation token</param>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToKlineUpdatesAsync(
            string symbol,
            CoinbaseDerivativesKlineInterval resolution,
            Action<DataEvent<CoinbaseDerivativesKlineUpdate>> onMessage,
            CancellationToken ct = default);

        /// <summary>
        /// Subscribe to perpetual funding updates
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.cdp.coinbase.com/api-reference/coinbase-deribit-app-api/websocket/market-data/perpetualinstrument_nameinterval" /><br />
        /// Endpoint:<br />
        /// WSS perpetual.{symbol}.{interval}
        /// </para>
        /// </summary>
        /// <param name="symbol">The symbol</param>
        /// <param name="onMessage">The update handler</param>
        /// <param name="interval">The update interval</param>
        /// <param name="ct">The cancellation token</param>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToPerpetualFundingUpdatesAsync(
            string symbol,
            Action<DataEvent<CoinbaseDerivativesPerpetualFunding>> onMessage,
            CoinbaseDerivativesTickerUpdateInterval interval = CoinbaseDerivativesTickerUpdateInterval.HundredMilliseconds,
            CancellationToken ct = default);

        /// <summary>
        /// Subscribe to price index updates
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.cdp.coinbase.com/api-reference/coinbase-deribit-app-api/websocket/market-data/deribit_price_indexindex_name" /><br />
        /// Endpoint:<br />
        /// WSS deribit_price_index.{indexName}
        /// </para>
        /// </summary>
        /// <param name="indexName">The price index name</param>
        /// <param name="onMessage">The update handler</param>
        /// <param name="ct">The cancellation token</param>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToIndexPriceUpdatesAsync(
            string indexName,
            Action<DataEvent<CoinbaseDerivativesIndexPriceUpdate>> onMessage,
            CancellationToken ct = default);

        /// <summary>
        /// Subscribe to grouped order book snapshots
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.cdp.coinbase.com/api-reference/coinbase-deribit-app-api/websocket/orderbook/bookinstrument_namegroupdepthinterval" /><br />
        /// Endpoint:<br />
        /// WSS book.{symbol}.{group}.{depth}.{interval}
        /// </para>
        /// </summary>
        /// <param name="symbol">The symbol</param>
        /// <param name="depth">The number of levels per side</param>
        /// <param name="onMessage">The update handler</param>
        /// <param name="group">The price grouping size</param>
        /// <param name="interval">The update interval</param>
        /// <param name="ct">The cancellation token</param>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToGroupedOrderBookUpdatesAsync(
            string symbol,
            int depth,
            Action<DataEvent<CoinbaseDerivativesGroupedOrderBook>> onMessage,
            int? group = null,
            CoinbaseDerivativesTickerUpdateInterval interval = CoinbaseDerivativesTickerUpdateInterval.HundredMilliseconds,
            CancellationToken ct = default);

        /// <summary>
        /// Get Order Book
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.cdp.coinbase.com/api-reference/market-data/public-get_order_book" /><br />
        /// Endpoint:<br />
        /// WSS public/get_order_book
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>instrument_name</c>"] Symbol</param>
        /// <param name="depth">["<c>depth</c>"] Depth</param>
        /// <param name="ct">Cancellation token</param>
        Task<QueryResult<CoinbaseDerivativesOrderBook>> GetOrderBookAsync(
            string symbol,
            int? depth = null,
            CancellationToken ct = default);
    }
}
