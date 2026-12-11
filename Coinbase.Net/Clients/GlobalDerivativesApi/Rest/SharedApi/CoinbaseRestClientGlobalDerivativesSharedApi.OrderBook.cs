using CryptoExchange.Net.Objects;
using CryptoExchange.Net.SharedApis;
using System.Threading;
using System.Threading.Tasks;

namespace Coinbase.Net.Clients.GlobalDerivativesApi
{
    internal partial class CoinbaseRestClientGlobalDerivativesSharedApi
    {
        #region Get Book Ticker

        public GetBookTickerOptions GetBookTickerOptions { get; } = new GetBookTickerOptions(_exchangeName, false);

        async Task<IExchangeCallResult<SharedBookTicker>> IGetBookTicker.GetBookTickerAsync(GetBookTickerRequest request, CancellationToken ct)
            => await GetBookTickerAsync(request, ct).ConfigureAwait(false);

        public async Task<HttpResult<SharedBookTicker>> GetBookTickerAsync(GetBookTickerRequest request, CancellationToken ct)
        {
            var validationError = GetBookTickerOptions.ValidateRequest(request, this);
            if (validationError != null)
                return HttpResult.Fail<SharedBookTicker>(Exchange, validationError);

            var symbol = request.Symbol!.GetSymbol(FormatSymbol);

            var result = await _api.ExchangeData.GetTickerAsync(symbol, ct).ConfigureAwait(false);
            return result.Success
                ? HttpResult.Ok(
                    result,
                    new SharedBookTicker(
                        request.Symbol!,
                        symbol,
                        result.Data.BestAskPrice ?? 0,
                        new SharedOrderQuantity(result.Data.BestAskQuantity),
                        result.Data.BestBidPrice ?? 0,
                        new SharedOrderQuantity(result.Data.BestBidQuantity)))
                : HttpResult.Fail<SharedBookTicker>(result);
        }

        #endregion

        #region Get Order Book

        public GetOrderBookOptions GetOrderBookOptions { get; } = new GetOrderBookOptions(_exchangeName, new[] { 1, 5, 10, 20, 50, 100, 1000, 10000 }, false);

        async Task<IExchangeCallResult<SharedOrderBook>> IGetOrderBook.GetOrderBookAsync(GetOrderBookRequest request, CancellationToken ct)
            => await GetOrderBookAsync(request, ct).ConfigureAwait(false);

        public async Task<HttpResult<SharedOrderBook>> GetOrderBookAsync(GetOrderBookRequest request, CancellationToken ct)
        {
            var validationError = GetOrderBookOptions.ValidateRequest(request, this);
            if (validationError != null)
                return HttpResult.Fail<SharedOrderBook>(Exchange, validationError);

            var symbol = request.Symbol!.GetSymbol(FormatSymbol);

            var result = await _api.ExchangeData.GetOrderBookAsync(symbol, request.Limit.HasValue ? GetOrderBookOptions.DepthSupport.GetSupportedDepth(request.Limit.Value) : null, ct).ConfigureAwait(false);
            return result.Success ? HttpResult.Ok(result, new SharedOrderBook(SharedQuantityType.BaseAsset, result.Data.SequenceNumber, result.Data.Asks, result.Data.Bids)) : HttpResult.Fail<SharedOrderBook>(result);
        }

        #endregion
    }
}
