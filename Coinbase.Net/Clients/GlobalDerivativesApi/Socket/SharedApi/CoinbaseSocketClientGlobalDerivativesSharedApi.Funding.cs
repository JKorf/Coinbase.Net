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
        #region Subscribe Funding Info

        public SubscribeFundingInfoOptions SubscribeFundingInfoOptions { get; } = new SubscribeFundingInfoOptions(_exchangeName, false)
        {
            ParameterRuleOverrides = [RequestParameterRuleOverride<SubscribeFundingInfoRequest>.Required(x => x.Symbol)]
        };

        public Task<WebSocketResult<UpdateSubscription>> SubscribeToFundingInfoUpdatesAsync(
            SubscribeFundingInfoRequest request,
            Action<DataEvent<SharedFundingInfo>> handler,
            CancellationToken ct)
        {
            var validationError = SubscribeFundingInfoOptions.ValidateRequest(request, this);
            if (validationError != null)
                return Task.FromResult(WebSocketResult.Fail<UpdateSubscription>(Exchange, validationError));

            return _api.ExchangeData.SubscribeToTickerUpdatesAsync(
                request.Symbol!.GetSymbol(FormatSymbol),
                update =>
                {
                    if (update.Data.Funding8h.HasValue)
                        handler(update.ToType(new SharedFundingInfo(update.Data.Funding8h.Value, null, null)));
                },
                ct: ct);
        }

        #endregion
    }
}
