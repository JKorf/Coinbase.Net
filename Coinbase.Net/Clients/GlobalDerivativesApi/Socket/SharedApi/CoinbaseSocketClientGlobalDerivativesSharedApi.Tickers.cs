using CryptoExchange.Net.Objects;
using CryptoExchange.Net.Objects.Sockets;
using CryptoExchange.Net.SharedApis;
using static Coinbase.Net.Clients.GlobalDerivativesApi.CoinbaseRestClientGlobalDerivativesSharedApi;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Coinbase.Net.Clients.GlobalDerivativesApi
{
    internal partial class CoinbaseSocketClientGlobalDerivativesSharedApi
    {
        #region Subscribe Ticker

        public SubscribeTickerOptions SubscribeTickerOptions { get; } = new SubscribeTickerOptions(_exchangeName)
        {
            ParameterRuleOverrides = [RequestParameterRuleOverride<SubscribeTickerRequest>.Required(x => x.Symbol)]
        };

        public Task<WebSocketResult<UpdateSubscription>> SubscribeToTickerUpdatesAsync(
            SubscribeTickerRequest request,
            Action<DataEvent<SharedTicker>> handler,
            CancellationToken ct)
        {
            var validationError = SubscribeTickerOptions.ValidateRequest(request, this);
            if (validationError != null)
                return Task.FromResult(WebSocketResult.Fail<UpdateSubscription>(Exchange, validationError));

            var symbol = request.Symbol!;
            return _api.ExchangeData.SubscribeToTickerUpdatesAsync(
                symbol.GetSymbol(FormatSymbol),
                update =>
                {
                    var ticker = update.Data;
                    handler(update.ToType<SharedTicker>(MapTicker(symbol, ticker.Symbol, ticker.Stats, ticker.LastPrice, ticker.MarkPrice, ticker.IndexPrice, ticker.Funding8h)));
                },
                ct: ct);
        }

        #endregion

        #region Subscribe Book Ticker

        public SubscribeBookTickerOptions SubscribeBookTickerOptions { get; } = new SubscribeBookTickerOptions(_exchangeName, false)
        {
            ParameterRuleOverrides = [RequestParameterRuleOverride<SubscribeBookTickerRequest>.Required(x => x.Symbol)]
        };

        public Task<WebSocketResult<UpdateSubscription>> SubscribeToBookTickerUpdatesAsync(
            SubscribeBookTickerRequest request,
            Action<DataEvent<SharedBookTicker>> handler,
            CancellationToken ct)
        {
            var validationError = SubscribeBookTickerOptions.ValidateRequest(request, this);
            if (validationError != null)
                return Task.FromResult(WebSocketResult.Fail<UpdateSubscription>(Exchange, validationError));

            var symbol = request.Symbol!;
            return _api.ExchangeData.SubscribeToQuoteUpdatesAsync(
                symbol.GetSymbol(FormatSymbol),
                update => handler(update.ToType(new SharedBookTicker(
                    symbol,
                    update.Data.Symbol,
                    update.Data.BestAskPrice ?? 0,
                    MapQuantity(update.Data.BestAskQuantity),
                    update.Data.BestBidPrice ?? 0,
                    MapQuantity(update.Data.BestBidQuantity)))),
                ct);
        }

        #endregion
    }
}
