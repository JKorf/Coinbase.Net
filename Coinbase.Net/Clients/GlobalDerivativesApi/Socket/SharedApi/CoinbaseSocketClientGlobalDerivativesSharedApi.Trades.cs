using CryptoExchange.Net.Objects;
using CryptoExchange.Net.Objects.Sockets;
using CryptoExchange.Net.SharedApis;
using static Coinbase.Net.Clients.GlobalDerivativesApi.CoinbaseRestClientGlobalDerivativesSharedApi;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Coinbase.Net.Clients.GlobalDerivativesApi
{
    internal partial class CoinbaseSocketClientGlobalDerivativesSharedApi
    {
        #region Subscribe Trades

        public SubscribeTradeOptions SubscribeTradeOptions { get; } = new SubscribeTradeOptions(_exchangeName, false)
        {
            ParameterRuleOverrides = [RequestParameterRuleOverride<SubscribeTradeRequest>.Required(x => x.Symbol)]
        };

        public Task<WebSocketResult<UpdateSubscription>> SubscribeToTradeUpdatesAsync(
            SubscribeTradeRequest request,
            Action<DataEvent<SharedTrade[]>> handler,
            CancellationToken ct)
        {
            var validationError = SubscribeTradeOptions.ValidateRequest(request, this);
            if (validationError != null)
                return Task.FromResult(WebSocketResult.Fail<UpdateSubscription>(Exchange, validationError));

            var symbol = request.Symbol!;
            return _api.ExchangeData.SubscribeToTradeUpdatesAsync(
                symbol.GetSymbol(FormatSymbol),
                update => handler(update.ToType(update.Data.Where(x => x.Price != null && x.Timestamp != null).Select(trade => MapTrade(symbol, trade)).ToArray())),
                ct: ct);
        }

        #endregion
    }
}
