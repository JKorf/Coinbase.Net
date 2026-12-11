using CryptoExchange.Net.Objects;
using CryptoExchange.Net.Objects.Sockets;
using CryptoExchange.Net.SharedApis;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Coinbase.Net.Clients.GlobalDerivativesApi
{
    internal partial class CoinbaseSocketClientGlobalDerivativesSharedApi
    {
        #region Subscribe Mark Price

        public SubscribeMarkPriceOptions SubscribeMarkPriceOptions { get; } = new SubscribeMarkPriceOptions(_exchangeName, false)
        {
            ParameterRuleOverrides = [RequestParameterRuleOverride<SubscribeMarkPriceRequest>.Required(x => x.Symbol)]
        };

        public Task<WebSocketResult<UpdateSubscription>> SubscribeToMarkPriceUpdatesAsync(
            SubscribeMarkPriceRequest request,
            Action<DataEvent<SharedMarkPrice>> handler,
            CancellationToken ct)
        {
            var validationError = SubscribeMarkPriceOptions.ValidateRequest(request, this);
            if (validationError != null)
                return Task.FromResult(WebSocketResult.Fail<UpdateSubscription>(Exchange, validationError));

            var symbol = request.Symbol!;
            return _api.ExchangeData.SubscribeToTickerUpdatesAsync(
                symbol.GetSymbol(FormatSymbol),
                update =>
                {
                    if (update.Data.MarkPrice is decimal price)
                        handler(update.ToType(new SharedMarkPrice(symbol, update.Data.Symbol, price)));
                },
                ct: ct);
        }

        #endregion

        #region Subscribe Index Price

        public SubscribeIndexPriceOptions SubscribeIndexPriceOptions { get; } = new SubscribeIndexPriceOptions(_exchangeName, false)
        {
            ParameterRuleOverrides = [RequestParameterRuleOverride<SubscribeIndexPriceRequest>.Required(x => x.Symbol)]
        };

        public Task<WebSocketResult<UpdateSubscription>> SubscribeToIndexPriceUpdatesAsync(
            SubscribeIndexPriceRequest request,
            Action<DataEvent<SharedIndexPrice>> handler,
            CancellationToken ct)
        {
            var validationError = SubscribeIndexPriceOptions.ValidateRequest(request, this);
            if (validationError != null)
                return Task.FromResult(WebSocketResult.Fail<UpdateSubscription>(Exchange, validationError));

            var symbol = request.Symbol!;
            return _api.ExchangeData.SubscribeToTickerUpdatesAsync(
                symbol.GetSymbol(FormatSymbol),
                update =>
                {
                    if (update.Data.IndexPrice is decimal price)
                        handler(update.ToType(new SharedIndexPrice(symbol, update.Data.Symbol, price)));
                },
                ct: ct);
        }

        #endregion
    }
}
