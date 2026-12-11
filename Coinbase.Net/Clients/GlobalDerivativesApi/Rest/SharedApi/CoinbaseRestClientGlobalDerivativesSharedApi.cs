using Coinbase.Net.Interfaces.Clients.GlobalDerivativesApi;
using CryptoExchange.Net.SharedApis;

namespace Coinbase.Net.Clients.GlobalDerivativesApi
{
    internal partial class CoinbaseRestClientGlobalDerivativesSharedApi : SharedApiBase, ICoinbaseRestClientGlobalDerivativesSharedApi
    {
        private const string _exchangeName = "Coinbase";
        private const string _topicId = "CoinbaseGlobalDerivatives";

        private readonly CoinbaseRestClientGlobalDerivativesApi _api;

        public CoinbaseRestClientGlobalDerivativesSharedApi(CoinbaseRestClientGlobalDerivativesApi api)
            : base(
                SharedTransport.Rest,
                api,
                [TradingMode.PerpetualLinear],
                () => api.Authenticated,
                api.FormatSymbol)
        {
            _api = api;

            SetCapabilities(
                GetAllAssetsOptions,
                GetAssetOptions,
                GetFuturesSymbolsOptions,
                GetTickerOptions,
                GetAllTickersOptions,
                GetBookTickerOptions,
                GetOrderBookOptions,
                GetKlinesOptions,
                GetRecentTradesOptions,
                GetTradeHistoryOptions,
                GetMarkPriceOptions,
                GetAllMarkPricesOptions,
                GetIndexPriceOptions,
                GetAllIndexPricesOptions,
                GetOpenInterestOptions,
                GetBalancesOptions,
                GetFeeOptions,
                GetLedgerOptions,
                GetFundingInfoOptions,
                GetFundingRateHistoryOptions,
                GetUserFundingHistoryOptions,
                GetLeverageOptions,
                SetLeverageOptions,
                GetPositionsOptions,
                CloseFullPositionOptions,
                PlaceFuturesOrderOptions,
                GetFuturesOrderOptions,
                GetFuturesOrderByClientOrderIdOptions,
                EditFuturesOrderOptions,
                EditFuturesOrderByClientOrderIdOptions,
                CancelFuturesOrderOptions,
                CancelFuturesOrderByClientOrderIdOptions,
                CancelAllFuturesOrdersOptions,
                CancelAllFuturesSymbolOrdersOptions,
                GetOpenFuturesOrdersOptions,
                GetClosedFuturesOrdersOptions,
                GetFuturesOrderTradesOptions,
                GetFuturesUserTradeHistoryOptions,
                PlaceFuturesTriggerOrderOptions,
                GetFuturesTriggerOrderOptions,
                CancelFuturesTriggerOrderOptions);
        }

        public override SharedClientInfo Discover() => SharedUtils.GetClientInfo(CoinbaseExchange.Metadata, this);
    }
}
