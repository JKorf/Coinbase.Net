using Coinbase.Net.Enums;
using Coinbase.Net.Objects.Models;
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
        #region Get Futures Symbols

        public GetFuturesSymbolsOptions GetFuturesSymbolsOptions { get; } = new GetFuturesSymbolsOptions(_exchangeName, false);

        async Task<IExchangeCallResult<SharedFuturesSymbol[]>> IGetFuturesSymbols.GetFuturesSymbolsAsync(GetSymbolsRequest request, CancellationToken ct)
            => await GetFuturesSymbolsAsync(request, ct).ConfigureAwait(false);

        public async Task<HttpResult<SharedFuturesSymbol[]>> GetFuturesSymbolsAsync(GetSymbolsRequest request, CancellationToken ct)
        {
            var validationError = GetFuturesSymbolsOptions.ValidateRequest(request, this);
            if (validationError != null)
                return HttpResult.Fail<SharedFuturesSymbol[]>(Exchange, validationError);

            var result = await _api.ExchangeData.GetSymbolsAsync("any", CoinbaseDerivativesSymbolKind.Future, ct: ct).ConfigureAwait(false);
            if (!result.Success)
                return HttpResult.Fail<SharedFuturesSymbol[]>(result);

            var symbols = result.Data.Where(IsLinearPerpetual).Select(MapFuturesSymbol).ToArray();
            ExchangeSymbolCache.UpdateSymbolInfo(_topicId, _api.EnvironmentName, "futures", symbols);
            return HttpResult.Ok(result, SharedUtils.ApplySymbolFilter(symbols, request));
        }

        public SharedSymbolCatalog? FuturesSymbolCatalog => ExchangeSymbolCache.GetSymbolCatalog(_exchangeName, _topicId, _api.EnvironmentName, "futures");

        public async Task<ExchangeCallResult<SharedSymbol[]>> GetFuturesSymbolsForBaseAssetAsync(string baseAsset)
        {
            var error = await EnsureFuturesSymbolsCachedAsync().ConfigureAwait(false);
            return error == null
                ? ExchangeCallResult<SharedSymbol[]>.Ok(Exchange, ExchangeSymbolCache.GetSymbolsForBaseAsset(_topicId, _api.EnvironmentName, "futures", baseAsset))
                : ExchangeCallResult<SharedSymbol[]>.Fail(Exchange, error);
        }

        public async Task<ExchangeCallResult<bool>> SupportsFuturesSymbolAsync(SharedSymbol symbol)
        {
            var error = await EnsureFuturesSymbolsCachedAsync().ConfigureAwait(false);
            return error == null
                ? ExchangeCallResult<bool>.Ok(Exchange, ExchangeSymbolCache.SupportsSymbol(_topicId, _api.EnvironmentName, "futures", symbol))
                : ExchangeCallResult<bool>.Fail(Exchange, error);
        }

        public async Task<ExchangeCallResult<bool>> SupportsFuturesSymbolAsync(string symbolName)
        {
            var error = await EnsureFuturesSymbolsCachedAsync().ConfigureAwait(false);
            return error == null
                ? ExchangeCallResult<bool>.Ok(Exchange, ExchangeSymbolCache.SupportsSymbol(_topicId, _api.EnvironmentName, "futures", symbolName))
                : ExchangeCallResult<bool>.Fail(Exchange, error);
        }

        private async Task<Error?> EnsureFuturesSymbolsCachedAsync()
        {
            if (ExchangeSymbolCache.HasCached(_topicId, _api.EnvironmentName, "futures"))
                return null;

            var result = await GetFuturesSymbolsAsync(new GetSymbolsRequest(), default).ConfigureAwait(false);
            return result.Error;
        }

        private static SharedFuturesSymbol MapFuturesSymbol(CoinbaseDerivativesSymbol symbol)
        {
            var (baseAssetType, baseAssetSubType) = MapBaseAssetType(symbol);
            return new SharedFuturesSymbol(TradingMode.PerpetualLinear, symbol.BaseAsset, symbol.QuoteAsset, symbol.Symbol, symbol.IsActive == true)
            {
                BaseAssetType = baseAssetType,
                BaseAssetSubType = baseAssetSubType,
                ContractSize = symbol.ContractSize,
                MinTradeQuantity = symbol.MinTradeQuantity,
                QuantityStep = symbol.QtyTickSize ?? (symbol.LotSize * symbol.ContractSize) ?? symbol.ContractSize,
                PriceStep = symbol.TickSize,
                MaxLongLeverage = symbol.MaxLeverage,
                MaxShortLeverage = symbol.MaxLeverage,
                MakerFeePercentage = symbol.MakerCommission * 100,
                TakerFeePercentage = symbol.TakerCommission * 100,
                QuoteAssetSubType = LibraryHelpers.IsStableCoin(symbol.QuoteAsset) ? SharedAssetSubType.StableCoin : null
            };
        }

        #endregion

        private static bool IsLinearPerpetual(CoinbaseDerivativesSymbol symbol)
            => ParsePerpetualSymbol(symbol.Symbol) != null && symbol.FutureType != CoinbaseDerivativesSymbolFutureType.Reversed && symbol.InstrumentType != "reversed";

        private static (SharedAssetType Type, SharedAssetSubType? SubType) MapBaseAssetType(CoinbaseDerivativesSymbol symbol)
            => symbol.UnderlyingType switch
            {
                CoinbaseDerivativesSymbolUnderlyingType.Crypto => (SharedAssetType.Crypto, LibraryHelpers.IsStableCoin(symbol.BaseAsset) ? SharedAssetSubType.StableCoin : null),
                CoinbaseDerivativesSymbolUnderlyingType.CryptoIndex => (SharedAssetType.Crypto, null),
                null when LibraryHelpers.IsStableCoin(symbol.BaseAsset) => (SharedAssetType.Crypto, SharedAssetSubType.StableCoin),
                CoinbaseDerivativesSymbolUnderlyingType.Equity or CoinbaseDerivativesSymbolUnderlyingType.Preipo or CoinbaseDerivativesSymbolUnderlyingType.EquityEtf or CoinbaseDerivativesSymbolUnderlyingType.Adr
                    or CoinbaseDerivativesSymbolUnderlyingType.ForeignEquity or CoinbaseDerivativesSymbolUnderlyingType.EquityIndex => (SharedAssetType.TradFi, SharedAssetSubType.Equity),
                CoinbaseDerivativesSymbolUnderlyingType.Commodity or CoinbaseDerivativesSymbolUnderlyingType.CommodityIndex or CoinbaseDerivativesSymbolUnderlyingType.CommodityEtf => (SharedAssetType.TradFi, SharedAssetSubType.Commodity),
                _ => (SharedAssetType.Unspecified, null)
            };

        internal static SharedSymbol? ParsePerpetualSymbol(string symbol)
        {
            const string suffix = "-PERPETUAL";
            if (!symbol.EndsWith(suffix, StringComparison.Ordinal))
                return null;

            var product = symbol.Substring(0, symbol.Length - suffix.Length);
            var separator = product.LastIndexOf('_');
            return separator > 0 && separator < product.Length - 1
                ? new SharedSymbol(TradingMode.PerpetualLinear, product.Substring(0, separator), product.Substring(separator + 1), symbol)
                : null;
        }
    }
}
