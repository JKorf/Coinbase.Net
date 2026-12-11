using Coinbase.Net.Enums;
using Coinbase.Net.Interfaces.Clients.GlobalDerivativesApi;
using Coinbase.Net.Objects.Models;
using CryptoExchange.Net.Converters.SystemTextJson;
using CryptoExchange.Net.Objects;
using CryptoExchange.Net.Objects.Sockets;
using System;
using System.Globalization;
using System.Threading;
using System.Threading.Tasks;

namespace Coinbase.Net.Clients.GlobalDerivativesApi
{
    internal class CoinbaseSocketClientGlobalDerivativesApiExchangeData : ICoinbaseSocketClientGlobalDerivativesApiExchangeData
    {
        private readonly CoinbaseSocketClientGlobalDerivativesApi _baseClient;

        public CoinbaseSocketClientGlobalDerivativesApiExchangeData(CoinbaseSocketClientGlobalDerivativesApi baseClient)
        {
            _baseClient = baseClient;
        }

        /// <inheritdoc />
        public Task<WebSocketResult<UpdateSubscription>> SubscribeToTickerUpdatesAsync(
            string symbol,
            Action<DataEvent<CoinbaseDerivativesTicker>> onMessage,
            CoinbaseDerivativesTickerUpdateInterval interval = CoinbaseDerivativesTickerUpdateInterval.HundredMilliseconds,
            CancellationToken ct = default)
            => _baseClient.SubscribeChannelAsync(
                $"ticker.{symbol}.{EnumConverter.GetString(interval)}",
                onMessage,
                ct,
                authenticated: interval == CoinbaseDerivativesTickerUpdateInterval.Raw,
                symbol: symbol,
                timestamp: data => data.Timestamp);

        /// <inheritdoc />
        public Task<WebSocketResult<UpdateSubscription>> SubscribeToQuoteUpdatesAsync(
            string symbol,
            Action<DataEvent<CoinbaseDerivativesQuote>> onMessage,
            CancellationToken ct = default)
            => _baseClient.SubscribeChannelAsync(
                $"quote.{symbol}",
                onMessage,
                ct,
                symbol: symbol,
                timestamp: data => data.Timestamp);

        /// <inheritdoc />
        public Task<WebSocketResult<UpdateSubscription>> SubscribeToOrderBookUpdatesAsync(
            string symbol,
            Action<DataEvent<CoinbaseDerivativesOrderBookUpdate>> onMessage,
            CoinbaseDerivativesTickerUpdateInterval interval = CoinbaseDerivativesTickerUpdateInterval.HundredMilliseconds,
            CancellationToken ct = default)
            => _baseClient.SubscribeChannelAsync(
                $"book.{symbol}.{EnumConverter.GetString(interval)}",
                onMessage,
                ct,
                authenticated: interval == CoinbaseDerivativesTickerUpdateInterval.Raw,
                symbol: symbol,
                timestamp: data => data.Timestamp,
                updateType: data => data.Type == CoinbaseDerivativesNotificationType.Snapshot ? SocketUpdateType.Snapshot : SocketUpdateType.Update,
                sequenceNumber: data => data.SequenceNumber);

        /// <inheritdoc />
        public Task<WebSocketResult<UpdateSubscription>> SubscribeToTradeUpdatesAsync(
            string symbol,
            Action<DataEvent<CoinbaseDerivativesPublicTrade[]>> onMessage,
            CoinbaseDerivativesTickerUpdateInterval interval = CoinbaseDerivativesTickerUpdateInterval.HundredMilliseconds,
            CancellationToken ct = default)
            => _baseClient.SubscribeChannelAsync(
                $"trades.{symbol}.{EnumConverter.GetString(interval)}",
                onMessage,
                ct,
                authenticated: interval == CoinbaseDerivativesTickerUpdateInterval.Raw,
                symbol: symbol);

        /// <inheritdoc />
        public Task<WebSocketResult<UpdateSubscription>> SubscribeToTradeUpdatesByAssetAsync(
            CoinbaseDerivativesSymbolKind kind,
            string asset,
            Action<DataEvent<CoinbaseDerivativesPublicTrade[]>> onMessage,
            CoinbaseDerivativesTickerUpdateInterval interval = CoinbaseDerivativesTickerUpdateInterval.HundredMilliseconds,
            CancellationToken ct = default)
            => _baseClient.SubscribeChannelAsync(
                $"trades.{EnumConverter.GetString(kind)}.{asset}.{EnumConverter.GetString(interval)}",
                onMessage,
                ct,
                authenticated: interval == CoinbaseDerivativesTickerUpdateInterval.Raw);

        /// <inheritdoc />
        public Task<WebSocketResult<UpdateSubscription>> SubscribeToKlineUpdatesAsync(
            string symbol,
            CoinbaseDerivativesKlineInterval resolution,
            Action<DataEvent<CoinbaseDerivativesKlineUpdate>> onMessage,
            CancellationToken ct = default)
            => _baseClient.SubscribeChannelAsync(
                $"chart.trades.{symbol}.{EnumConverter.GetString(resolution)}",
                onMessage,
                ct,
                symbol: symbol,
                timestamp: data => data.Timestamp);

        /// <inheritdoc />
        public Task<WebSocketResult<UpdateSubscription>> SubscribeToPerpetualFundingUpdatesAsync(
            string symbol,
            Action<DataEvent<CoinbaseDerivativesPerpetualFunding>> onMessage,
            CoinbaseDerivativesTickerUpdateInterval interval = CoinbaseDerivativesTickerUpdateInterval.HundredMilliseconds,
            CancellationToken ct = default)
            => _baseClient.SubscribeChannelAsync(
                $"perpetual.{symbol}.{EnumConverter.GetString(interval)}",
                onMessage,
                ct,
                authenticated: interval == CoinbaseDerivativesTickerUpdateInterval.Raw,
                symbol: symbol,
                timestamp: data => data.Timestamp);

        /// <inheritdoc />
        public Task<WebSocketResult<UpdateSubscription>> SubscribeToIndexPriceUpdatesAsync(
            string indexName,
            Action<DataEvent<CoinbaseDerivativesIndexPriceUpdate>> onMessage,
            CancellationToken ct = default)
            => _baseClient.SubscribeChannelAsync(
                $"deribit_price_index.{indexName}",
                onMessage,
                ct,
                timestamp: data => data.Timestamp);

        /// <inheritdoc />
        public Task<WebSocketResult<UpdateSubscription>> SubscribeToGroupedOrderBookUpdatesAsync(
            string symbol,
            int depth,
            Action<DataEvent<CoinbaseDerivativesGroupedOrderBook>> onMessage,
            int? group = null,
            CoinbaseDerivativesTickerUpdateInterval interval = CoinbaseDerivativesTickerUpdateInterval.HundredMilliseconds,
            CancellationToken ct = default)
        {
            if (depth is not (1 or 10 or 20))
                throw new ArgumentOutOfRangeException(nameof(depth));

            if (group is not (null or 1 or 2 or 5 or 10 or 25 or 100 or 250))
                throw new ArgumentOutOfRangeException(nameof(group));

            var priceGrouping = group?.ToString(CultureInfo.InvariantCulture);
            return _baseClient.SubscribeChannelAsync(
                $"book.{symbol}.{priceGrouping ?? "none"}.{depth}.{EnumConverter.GetString(interval)}",
                onMessage,
                ct,
                authenticated: interval == CoinbaseDerivativesTickerUpdateInterval.Raw,
                symbol: symbol,
                timestamp: data => data.Timestamp,
                updateType: _ => SocketUpdateType.Snapshot,
                sequenceNumber: data => data.SequenceNumber);
        }

        /// <inheritdoc />
        public Task<QueryResult<CoinbaseDerivativesOrderBook>> GetOrderBookAsync(
            string symbol,
            int? depth = null,
            CancellationToken ct = default)
        {
            var parameters = new Parameters(ParameterSerializationSettings.Default);
            parameters.Add("instrument_name", symbol);
            parameters.Add("depth", depth);
            return _baseClient.QueryAsync<CoinbaseDerivativesOrderBook>("public/get_order_book", parameters, ct);
        }
    }
}
