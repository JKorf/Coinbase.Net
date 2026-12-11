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
        #region Get Funding Info

        public GetFundingInfoOptions GetFundingInfoOptions { get; } = new GetFundingInfoOptions(_exchangeName, false, false, false, 0, false);

        async Task<IExchangeCallResult<SharedFundingInfo>> IGetFundingInfo.GetFundingInfoAsync(GetFundingInfoRequest request, CancellationToken ct)
            => await GetFundingInfoAsync(request, ct).ConfigureAwait(false);

        public async Task<HttpResult<SharedFundingInfo>> GetFundingInfoAsync(GetFundingInfoRequest request, CancellationToken ct)
        {
            var validationError = GetFundingInfoOptions.ValidateRequest(request, this);
            if (validationError != null)
                return HttpResult.Fail<SharedFundingInfo>(Exchange, validationError);

            var symbol = request.Symbol!.GetSymbol(FormatSymbol);

            var result = await _api.ExchangeData.GetTickerAsync(symbol, ct).ConfigureAwait(false);
            if (!result.Success)
                return HttpResult.Fail<SharedFundingInfo>(result);

            return result.Data.Funding8h is decimal rate
                ? HttpResult.Ok(result, new SharedFundingInfo(rate, null, null))
                : HttpResult.Fail<SharedFundingInfo>(result, new DeserializeError("The gateway did not return a current funding rate"));
        }

        #endregion

        #region Get Funding Rate History

        public GetFundingRateHistoryOptions GetFundingRateHistoryOptions { get; } = new GetFundingRateHistoryOptions(_exchangeName, true, true, true, 1000, false);

        async Task<IExchangeCallResult<SharedFundingRate[]>> IGetFundingRateHistory.GetFundingRateHistoryAsync(GetFundingRateHistoryRequest request, PageRequest? pageRequest, CancellationToken ct)
            => await GetFundingRateHistoryAsync(request, pageRequest, ct).ConfigureAwait(false);

        public async Task<HttpResult<SharedFundingRate[]>> GetFundingRateHistoryAsync(GetFundingRateHistoryRequest request, PageRequest? pageRequest, CancellationToken ct)
        {
            var validationError = GetFundingRateHistoryOptions.ValidateRequest(request, this);
            if (validationError != null)
                return HttpResult.Fail<SharedFundingRate[]>(Exchange, validationError);

            var symbol = request.Symbol!.GetSymbol(FormatSymbol);
            var direction = request.Direction ?? DataDirection.Descending;
            var endTime = request.EndTime ?? DateTime.UtcNow;
            var limit = request.Limit ?? 100;
            var period = TimeSpan.FromHours(limit);
            var page = Pagination.GetPaginationParameters(direction, limit, request.StartTime, endTime, pageRequest, maxPeriod: period);
            var pageEndTime = page.EndTime is DateTime pageEnd && pageEnd < endTime ? pageEnd : endTime;
            var pageStartTime = page.StartTime ?? pageEndTime - period;
            if (request.StartTime.HasValue && pageStartTime < request.StartTime.Value)
                pageStartTime = request.StartTime.Value;

            var result = await _api.ExchangeData.GetFundingRateHistoryAsync(symbol, pageStartTime, pageEndTime, ct).ConfigureAwait(false);
            if (!result.Success)
                return HttpResult.Fail<SharedFundingRate[]>(result);

            var rates = ExchangeHelpers.ApplyFilter(
                result.Data.Where(x => x.Interest8h != null && x.Timestamp != null),
                x => x.Timestamp!.Value,
                request.StartTime,
                request.EndTime,
                direction).Take(limit).ToArray();
            PageRequest? next = null;
            if (direction == DataDirection.Ascending && pageEndTime < endTime)
                next = new PageRequest { StartTime = (rates.LastOrDefault()?.Timestamp ?? pageEndTime).AddMilliseconds(1) };
            else if (direction == DataDirection.Descending && (request.StartTime < pageStartTime || (request.StartTime == null && rates.Length == limit)))
                next = new PageRequest { EndTime = (rates.LastOrDefault()?.Timestamp ?? pageStartTime).AddMilliseconds(-1) };
            return HttpResult.Ok(result, rates.Select(x => new SharedFundingRate(x.Interest8h!.Value, x.Timestamp!.Value)).ToArray(), next);
        }

        #endregion

        #region Get User Funding History

        public GetUserFundingHistoryOptions GetUserFundingHistoryOptions { get; } = new GetUserFundingHistoryOptions(_exchangeName, false, true, true, 1000, true)
        { ParameterRuleOverrides = [RequestParameterRuleOverride<GetUserFundingHistoryRequest>.Required(x => x.Symbol)] };

        async Task<IExchangeCallResult<SharedFundingFee[]>> IGetUserFundingHistory.GetUserFundingHistoryAsync(GetUserFundingHistoryRequest request, PageRequest? pageRequest, CancellationToken ct)
            => await GetUserFundingHistoryAsync(request, pageRequest, ct).ConfigureAwait(false);

        public async Task<HttpResult<SharedFundingFee[]>> GetUserFundingHistoryAsync(GetUserFundingHistoryRequest request, PageRequest? pageRequest, CancellationToken ct)
        {
            var validationError = GetUserFundingHistoryOptions.ValidateRequest(request, this);
            if (validationError != null)
                return HttpResult.Fail<SharedFundingFee[]>(Exchange, validationError);

            var sharedSymbol = request.Symbol!;
            var symbol = sharedSymbol.GetSymbol(FormatSymbol);
            var result = await _api.Trading.GetUserSettlementHistoryAsync(
                symbol,
                CoinbaseDerivativesSettlementType.Settlement,
                startTime: request.EndTime,
                continuation: pageRequest?.Cursor,
                limit: request.Limit ?? 100,
                ct: ct).ConfigureAwait(false);
            if (!result.Success)
                return HttpResult.Fail<SharedFundingFee[]>(result);

            var settlements = ExchangeHelpers.ApplyFilter(
                result.Data.Settlements.Where(x => x.Timestamp != null && x.Funding != null),
                x => x.Timestamp!.Value,
                request.StartTime,
                request.EndTime,
                DataDirection.Descending).ToArray();
            var next = string.IsNullOrEmpty(result.Data.Continuation) || result.Data.Settlements.Any(x => x.Timestamp < request.StartTime)
                ? null : new PageRequest { Cursor = result.Data.Continuation };
            return HttpResult.Ok(
                result,
                settlements.Select(x => new SharedFundingFee(x.Symbol, x.Funding!.Value, x.Timestamp!.Value)
                    {
                        Asset = sharedSymbol.QuoteAsset,
                        Side = x.Position > 0 ? SharedPositionSide.Long : x.Position < 0 ? SharedPositionSide.Short : null
                    }).ToArray(),
                next);
        }

        #endregion
    }
}
