using CryptoExchange.Net.Objects;
using CryptoExchange.Net.SharedApis;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Coinbase.Net.Clients.GlobalDerivativesApi
{
    internal partial class CoinbaseRestClientGlobalDerivativesSharedApi
    {
        #region Get Mark Price

        public GetMarkPriceOptions GetMarkPriceOptions { get; } = new GetMarkPriceOptions(_exchangeName, false);

        async Task<IExchangeCallResult<SharedMarkPrice>> IGetMarkPrice.GetMarkPriceAsync(GetMarkPriceRequest request, CancellationToken ct)
            => await GetMarkPriceAsync(request, ct).ConfigureAwait(false);

        public async Task<HttpResult<SharedMarkPrice>> GetMarkPriceAsync(GetMarkPriceRequest request, CancellationToken ct)
        {
            var validationError = GetMarkPriceOptions.ValidateRequest(request, this);
            if (validationError != null)
                return HttpResult.Fail<SharedMarkPrice>(Exchange, validationError);

            var symbol = request.Symbol!.GetSymbol(FormatSymbol);

            var result = await _api.ExchangeData.GetTickerAsync(symbol, ct).ConfigureAwait(false);
            if (!result.Success)
                return HttpResult.Fail<SharedMarkPrice>(result);

            return result.Data.MarkPrice is decimal price
                ? HttpResult.Ok(result, new SharedMarkPrice(request.Symbol!, symbol, price))
                : HttpResult.Fail<SharedMarkPrice>(result, new DeserializeError("The gateway did not return a mark price"));
        }

        #endregion

        #region Get Index Price

        public GetIndexPriceOptions GetIndexPriceOptions { get; } = new GetIndexPriceOptions(_exchangeName, false);

        async Task<IExchangeCallResult<SharedIndexPrice>> IGetIndexPrice.GetIndexPriceAsync(GetIndexPriceRequest request, CancellationToken ct)
            => await GetIndexPriceAsync(request, ct).ConfigureAwait(false);

        public async Task<HttpResult<SharedIndexPrice>> GetIndexPriceAsync(GetIndexPriceRequest request, CancellationToken ct)
        {
            var validationError = GetIndexPriceOptions.ValidateRequest(request, this);
            if (validationError != null)
                return HttpResult.Fail<SharedIndexPrice>(Exchange, validationError);

            var symbol = request.Symbol!.GetSymbol(FormatSymbol);

            var result = await _api.ExchangeData.GetTickerAsync(symbol, ct).ConfigureAwait(false);
            if (!result.Success)
                return HttpResult.Fail<SharedIndexPrice>(result);

            return result.Data.IndexPrice is decimal price
                ? HttpResult.Ok(result, new SharedIndexPrice(request.Symbol!, symbol, price))
                : HttpResult.Fail<SharedIndexPrice>(result, new DeserializeError("The gateway did not return a index price"));
        }

        #endregion

        #region Get Open Interest

        public GetOpenInterestOptions GetOpenInterestOptions { get; } = new GetOpenInterestOptions(_exchangeName, false);

        async Task<IExchangeCallResult<SharedOpenInterest>> IGetOpenInterest.GetOpenInterestAsync(GetOpenInterestRequest request, CancellationToken ct)
            => await GetOpenInterestAsync(request, ct).ConfigureAwait(false);

        public async Task<HttpResult<SharedOpenInterest>> GetOpenInterestAsync(GetOpenInterestRequest request, CancellationToken ct)
        {
            var validationError = GetOpenInterestOptions.ValidateRequest(request, this);
            if (validationError != null)
                return HttpResult.Fail<SharedOpenInterest>(Exchange, validationError);

            var symbol = request.Symbol!.GetSymbol(FormatSymbol);

            var result = await _api.ExchangeData.GetTickerAsync(symbol, ct).ConfigureAwait(false);
            return result.Success ? HttpResult.Ok(result, new SharedOpenInterest(new SharedOrderQuantity(result.Data.OpenInterest))) : HttpResult.Fail<SharedOpenInterest>(result);
        }

        #endregion

        #region Get All Mark Prices

        public GetAllMarkPricesOptions GetAllMarkPricesOptions { get; } = new GetAllMarkPricesOptions(_exchangeName, false);

        async Task<IExchangeCallResult<SharedMarkPrice[]>> IGetAllMarkPrices.GetAllMarkPricesAsync(GetAllMarkPricesRequest request, CancellationToken ct)
            => await GetAllMarkPricesAsync(request, ct).ConfigureAwait(false);

        public async Task<HttpResult<SharedMarkPrice[]>> GetAllMarkPricesAsync(GetAllMarkPricesRequest request, CancellationToken ct)
        {
            var validationError = GetAllMarkPricesOptions.ValidateRequest(request, this);
            if (validationError != null)
                return HttpResult.Fail<SharedMarkPrice[]>(Exchange, validationError);

            var result = await GetAllTickersAsync(new GetTickersRequest(request.TradingMode), ct).ConfigureAwait(false);
            return result.Success ? HttpResult.Ok(result, result.Data.OfType<SharedFuturesTicker>().Where(ticker => ticker.MarkPrice.HasValue).Select(ticker => new SharedMarkPrice(ticker.SharedSymbol, ticker.Symbol, ticker.MarkPrice!.Value)).ToArray()) : HttpResult.Fail<SharedMarkPrice[]>(result);
        }

        #endregion

        #region Get All Index Prices

        public GetAllIndexPricesOptions GetAllIndexPricesOptions { get; } = new GetAllIndexPricesOptions(_exchangeName, false);

        async Task<IExchangeCallResult<SharedIndexPrice[]>> IGetAllIndexPrices.GetAllIndexPricesAsync(GetAllIndexPricesRequest request, CancellationToken ct)
            => await GetAllIndexPricesAsync(request, ct).ConfigureAwait(false);

        public async Task<HttpResult<SharedIndexPrice[]>> GetAllIndexPricesAsync(GetAllIndexPricesRequest request, CancellationToken ct)
        {
            var validationError = GetAllIndexPricesOptions.ValidateRequest(request, this);
            if (validationError != null)
                return HttpResult.Fail<SharedIndexPrice[]>(Exchange, validationError);

            var result = await GetAllTickersAsync(new GetTickersRequest(request.TradingMode), ct).ConfigureAwait(false);
            if (!result.Success)
                return HttpResult.Fail<SharedIndexPrice[]>(result);

            return HttpResult.Ok(result, result.Data.OfType<SharedFuturesTicker>()
                .Where(x => x.IndexPrice.HasValue)
                .Select(x => new SharedIndexPrice(x.SharedSymbol, x.Symbol, x.IndexPrice!.Value)).ToArray());
        }

        #endregion
    }
}
