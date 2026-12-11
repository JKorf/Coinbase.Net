using Coinbase.Net.Enums;
using CryptoExchange.Net;
using CryptoExchange.Net.Objects;
using CryptoExchange.Net.SharedApis;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Coinbase.Net.Clients.GlobalDerivativesApi
{
    internal partial class CoinbaseRestClientGlobalDerivativesSharedApi
    {
        #region Get Klines

        public GetKlinesOptions GetKlinesOptions { get; } = new GetKlinesOptions(_exchangeName, true, true, true, 1000, false, SharedKlineInterval.OneMinute, SharedKlineInterval.ThreeMinutes, SharedKlineInterval.FiveMinutes, SharedKlineInterval.FifteenMinutes, SharedKlineInterval.ThirtyMinutes, SharedKlineInterval.OneHour, SharedKlineInterval.TwoHours, SharedKlineInterval.SixHours, SharedKlineInterval.TwelveHours, SharedKlineInterval.OneDay);

        async Task<IExchangeCallResult<SharedKline[]>> IGetKlines.GetKlinesAsync(GetKlinesRequest request, PageRequest? pageRequest, CancellationToken ct)
            => await GetKlinesAsync(request, pageRequest, ct).ConfigureAwait(false);

        public async Task<HttpResult<SharedKline[]>> GetKlinesAsync(GetKlinesRequest request, PageRequest? pageRequest, CancellationToken ct)
        {
            var validationError = GetKlinesOptions.ValidateRequest(request, this);
            if (validationError != null)
                return HttpResult.Fail<SharedKline[]>(Exchange, validationError);

            var sharedSymbol = request.Symbol!;
            var symbol = sharedSymbol.GetSymbol(FormatSymbol);
            var direction = request.Direction ?? DataDirection.Descending;
            var endTime = request.EndTime ?? DateTime.UtcNow;
            var limit = request.Limit ?? 500;
            var interval = TimeSpan.FromSeconds((int)request.Interval);
            var period = TimeSpan.FromTicks(interval.Ticks * limit);
            var page = Pagination.GetPaginationParameters(direction, limit, request.StartTime, endTime, pageRequest, maxPeriod: period);
            var pageEndTime = page.EndTime is DateTime pageEnd && pageEnd < endTime ? pageEnd : endTime;
            var pageStartTime = page.StartTime ?? pageEndTime - period;
            if (request.StartTime.HasValue && pageStartTime < request.StartTime.Value)
                pageStartTime = request.StartTime.Value;
            var result = await _api.ExchangeData.GetKlineDataAsync(symbol, MapKlineInterval(request.Interval), pageStartTime, pageEndTime, ct).ConfigureAwait(false);
            if (!result.Success)
                return HttpResult.Fail<SharedKline[]>(result);

            var data = result.Data;
            var ticks = data.Ticks ?? [];
            if (ticks.Length > 0 && (data.Open?.Length != ticks.Length || data.High?.Length != ticks.Length || data.Low?.Length != ticks.Length || data.Close?.Length != ticks.Length))
                return HttpResult.Fail<SharedKline[]>(result, new DeserializeError("The gateway returned inconsistent candle data"));

            var candles = ticks.Select((time, index) => new SharedKline(
                sharedSymbol,
                symbol,
                time,
                data.Close![index],
                data.High![index],
                data.Low![index],
                data.Open![index],
                new SharedOrderQuantity(
                    index < data.Quantity?.Length ? data.Quantity[index] : null,
                    index < data.Cost?.Length ? data.Cost[index] : null)));
            var filtered = ExchangeHelpers.ApplyFilter(candles, x => x.OpenTime, pageStartTime, pageEndTime, direction).Take(limit).ToArray();
            PageRequest? next = null;
            if (direction == DataDirection.Ascending && pageEndTime < endTime)
                next = new PageRequest { StartTime = pageEndTime };
            else if (direction == DataDirection.Descending && (request.StartTime < pageStartTime || (request.StartTime == null && filtered.Length == limit)))
                next = new PageRequest { EndTime = pageStartTime };
            return HttpResult.Ok(result, filtered, next);
        }

        #endregion

        internal static CoinbaseDerivativesKlineInterval MapKlineInterval(SharedKlineInterval interval)
            => interval switch
            {
                SharedKlineInterval.OneMinute => CoinbaseDerivativesKlineInterval.OneMinute,
                SharedKlineInterval.ThreeMinutes => CoinbaseDerivativesKlineInterval.ThreeMinutes,
                SharedKlineInterval.FiveMinutes => CoinbaseDerivativesKlineInterval.FiveMinutes,
                SharedKlineInterval.FifteenMinutes => CoinbaseDerivativesKlineInterval.FifteenMinutes,
                SharedKlineInterval.ThirtyMinutes => CoinbaseDerivativesKlineInterval.ThirtyMinutes,
                SharedKlineInterval.OneHour => CoinbaseDerivativesKlineInterval.OneHour,
                SharedKlineInterval.TwoHours => CoinbaseDerivativesKlineInterval.TwoHours,
                SharedKlineInterval.SixHours => CoinbaseDerivativesKlineInterval.SixHours,
                SharedKlineInterval.TwelveHours => CoinbaseDerivativesKlineInterval.TwelveHours,
                SharedKlineInterval.OneDay => CoinbaseDerivativesKlineInterval.OneDay,
                _ => throw new ArgumentOutOfRangeException(nameof(interval))
            };
    }
}
