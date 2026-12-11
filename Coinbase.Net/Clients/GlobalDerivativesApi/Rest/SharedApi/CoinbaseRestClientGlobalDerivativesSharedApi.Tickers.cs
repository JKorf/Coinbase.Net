using Coinbase.Net.Enums;
using Coinbase.Net.Objects.Models;
using CryptoExchange.Net.Objects;
using CryptoExchange.Net.SharedApis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Coinbase.Net.Clients.GlobalDerivativesApi
{
    internal partial class CoinbaseRestClientGlobalDerivativesSharedApi
    {
        #region Get Ticker

        public GetTickerOptions GetTickerOptions { get; } = new GetTickerOptions(_exchangeName);

        async Task<IExchangeCallResult<SharedTicker>> IGetTicker.GetTickerAsync(GetTickerRequest request, CancellationToken ct)
            => await GetTickerAsync(request, ct).ConfigureAwait(false);

        public async Task<HttpResult<SharedTicker>> GetTickerAsync(GetTickerRequest request, CancellationToken ct)
        {
            var validationError = GetTickerOptions.ValidateRequest(request, this);
            if (validationError != null)
                return HttpResult.Fail<SharedTicker>(Exchange, validationError);

            var symbol = request.Symbol!.GetSymbol(FormatSymbol);

            var result = await _api.ExchangeData.GetTickerAsync(symbol, ct).ConfigureAwait(false);
            return result.Success
                ? HttpResult.Ok<SharedTicker>(result, MapTicker(request.Symbol!, symbol, result.Data.Stats, result.Data.LastPrice, result.Data.MarkPrice, result.Data.IndexPrice, result.Data.Funding8h))
                : HttpResult.Fail<SharedTicker>(result);
        }

        #endregion

        #region Get All Tickers

        public GetAllTickersOptions GetAllTickersOptions { get; } = new GetAllTickersOptions(_exchangeName);

        async Task<IExchangeCallResult<SharedTicker[]>> IGetAllTickers.GetAllTickersAsync(GetTickersRequest request, CancellationToken ct)
            => await GetAllTickersAsync(request, ct).ConfigureAwait(false);

        public async Task<HttpResult<SharedTicker[]>> GetAllTickersAsync(GetTickersRequest request, CancellationToken ct)
        {
            var validationError = GetAllTickersOptions.ValidateRequest(request, this);
            if (validationError != null)
                return HttpResult.Fail<SharedTicker[]>(Exchange, validationError);

            var instruments = await _api.ExchangeData.GetSymbolsAsync("any", CoinbaseDerivativesSymbolKind.Future, ct: ct).ConfigureAwait(false);
            if (!instruments.Success)
                return HttpResult.Fail<SharedTicker[]>(instruments);

            var symbols = instruments.Data
                .Where(x => IsLinearPerpetual(x))
                .GroupBy(x => x.SettlementAsset ?? x.QuoteAsset, StringComparer.OrdinalIgnoreCase);
            var tickers = new Dictionary<string, SharedTicker>(StringComparer.Ordinal);
            foreach (var group in symbols)
            {
                var result = await _api.ExchangeData.GetTickersByAssetAsync(group.Key, CoinbaseDerivativesTradeSymbolKind.Future, ct: ct).ConfigureAwait(false);
                if (!result.Success)
                    return HttpResult.Fail<SharedTicker[]>(result);

                var names = new HashSet<string>(group.Select(x => x.Symbol), StringComparer.Ordinal);
                foreach (var ticker in result.Data)
                {
                    var symbol = ParsePerpetualSymbol(ticker.Symbol);
                    if (symbol != null && names.Contains(ticker.Symbol))
                        tickers[ticker.Symbol] = MapTicker(symbol, ticker.Symbol, ticker.Stats, ticker.LastPrice, ticker.MarkPrice, ticker.IndexPrice, ticker.Funding8h);
                }
            }

            return HttpResult.Ok(instruments, tickers.Values.ToArray());
        }

        #endregion

        internal static SharedFuturesTicker MapTicker(
            SharedSymbol symbol,
            string symbolName,
            CoinbaseDerivativesStats? stats,
            decimal? last,
            decimal? mark,
            decimal? index,
            decimal? funding)
            => new SharedFuturesTicker(
                symbol,
                symbolName,
                last,
                stats?.High,
                stats?.Low,
                new SharedOrderQuantity(stats?.Quantity, stats?.NotionalQuantity),
                stats?.PriceChange)
            {
                MarkPrice = mark,
                IndexPrice = index,
                FundingRate = funding
            };
    }
}
