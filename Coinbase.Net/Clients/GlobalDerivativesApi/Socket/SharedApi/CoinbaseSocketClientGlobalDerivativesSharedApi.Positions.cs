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
        #region Subscribe Positions

        public SubscribePositionOptions SubscribePositionOptions { get; } = new SubscribePositionOptions(_exchangeName, true);

        public Task<WebSocketResult<UpdateSubscription>> SubscribeToPositionUpdatesAsync(
            SubscribePositionRequest request,
            Action<DataEvent<SharedPosition[]>> handler,
            CancellationToken ct)
        {
            var validationError = SubscribePositionOptions.ValidateRequest(request, this);
            if (validationError != null)
                return Task.FromResult(WebSocketResult.Fail<UpdateSubscription>(Exchange, validationError));

            return _api.Trading.SubscribeToUserChangesUpdatesByAssetAsync(
                CoinbaseDerivativesSymbolKind.Future,
                "any",
                update =>
                {
                    var positions = update.Data.Positions
                        .Select(position => (Position: position, Symbol: ParsePerpetualSymbol(position.Symbol)))
                        .Where(x => x.Symbol != null)
                        .Select(x => MapPosition(x.Symbol!, x.Position)).ToArray();
                    if (positions.Length > 0)
                        handler(update.ToType(positions));
                },
                ct: ct);
        }

        #endregion
    }
}
