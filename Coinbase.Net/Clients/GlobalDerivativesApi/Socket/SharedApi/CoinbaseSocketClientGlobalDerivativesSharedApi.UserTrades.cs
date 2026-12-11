using Coinbase.Net.Enums;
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
        #region Subscribe User Trades

        public SubscribeUserTradeOptions SubscribeUserTradeOptions { get; } = new SubscribeUserTradeOptions(_exchangeName, true);

        public Task<WebSocketResult<UpdateSubscription>> SubscribeToUserTradeUpdatesAsync(
            SubscribeUserTradeRequest request,
            Action<DataEvent<SharedUserTrade[]>> handler,
            CancellationToken ct)
        {
            var validationError = SubscribeUserTradeOptions.ValidateRequest(request, this);
            if (validationError != null)
                return Task.FromResult(WebSocketResult.Fail<UpdateSubscription>(Exchange, validationError));

            return _api.Trading.SubscribeToUserChangesUpdatesByAssetAsync(
                CoinbaseDerivativesSymbolKind.Future,
                "any",
                update =>
                {
                    var trades = update.Data.Trades.Where(x => x.Price != null && x.Timestamp != null).Select(trade => (Trade: trade, Symbol: ParsePerpetualSymbol(trade.Symbol)))
                        .Where(x => x.Symbol != null)
                        .Select(x => MapUserTrade(x.Symbol, x.Trade)).ToArray();
                    if (trades.Length > 0)
                        handler(update.ToType(trades));
                },
                ct: ct);
        }

        #endregion
    }
}
