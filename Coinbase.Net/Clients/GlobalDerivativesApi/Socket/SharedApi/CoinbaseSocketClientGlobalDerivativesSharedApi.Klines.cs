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
        #region Subscribe Klines

        public SubscribeKlineOptions SubscribeKlineOptions { get; } = new SubscribeKlineOptions(
            _exchangeName,
            false,
            SharedKlineInterval.OneMinute,
            SharedKlineInterval.ThreeMinutes,
            SharedKlineInterval.FiveMinutes,
            SharedKlineInterval.FifteenMinutes,
            SharedKlineInterval.ThirtyMinutes,
            SharedKlineInterval.OneHour,
            SharedKlineInterval.TwoHours,
            SharedKlineInterval.SixHours,
            SharedKlineInterval.TwelveHours,
            SharedKlineInterval.OneDay)
        {
            ParameterRuleOverrides = [RequestParameterRuleOverride<SubscribeKlineRequest>.Required(x => x.Symbol)]
        };

        public Task<WebSocketResult<UpdateSubscription>> SubscribeToKlineUpdatesAsync(
            SubscribeKlineRequest request,
            Action<DataEvent<SharedKline>> handler,
            CancellationToken ct)
        {
            var validationError = SubscribeKlineOptions.ValidateRequest(request, this);
            if (validationError != null)
                return Task.FromResult(WebSocketResult.Fail<UpdateSubscription>(Exchange, validationError));

            var symbol = request.Symbol!;
            var name = symbol.GetSymbol(FormatSymbol);
            return _api.ExchangeData.SubscribeToKlineUpdatesAsync(
                name,
                MapKlineInterval(request.Interval),
                update => handler(update.ToType(new SharedKline(
                    symbol,
                    name,
                    update.Data.Timestamp,
                    update.Data.Close,
                    update.Data.High,
                    update.Data.Low,
                    update.Data.Open,
                    new SharedOrderQuantity(update.Data.Quantity, update.Data.QuoteQuantity)))),
                ct);
        }

        #endregion
    }
}
