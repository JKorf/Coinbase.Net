using CryptoExchange.Net.SharedApis;

namespace Coinbase.Net.Interfaces.Clients.GlobalDerivativesApi
{
    /// <summary>
    /// Shared REST capabilities for Global Derivatives
    /// </summary>
    public interface ICoinbaseRestClientGlobalDerivativesSharedApi :
        IGetAllAssetsRest,
        IGetAssetRest,
        IGetFuturesSymbolsRest,
        IGetTickerRest,
        IGetAllTickersRest,
        IGetBookTickerRest,
        IGetOrderBookRest,
        IGetKlinesRest,
        IGetRecentTradesRest,
        IGetTradeHistoryRest,
        IGetMarkPriceRest,
        IGetAllMarkPricesRest,
        IGetIndexPriceRest,
        IGetAllIndexPricesRest,
        IGetOpenInterestRest,
        IGetBalancesRest,
        IGetFeesRest,
        IGetLedgerRest,
        IGetFundingInfoRest,
        IGetFundingRateHistoryRest,
        IGetUserFundingHistoryRest,
        IGetLeverageRest,
        ISetLeverageRest,
        IGetPositionsRest,
        ICloseFullPositionRest,
        IPlaceFuturesOrderRest,
        IGetFuturesOrderRest,
        IGetFuturesOrderByClientOrderIdRest,
        IEditFuturesOrderRest,
        IEditFuturesOrderByClientOrderIdRest,
        ICancelFuturesOrderRest,
        ICancelFuturesOrderByClientOrderIdRest,
        ICancelAllFuturesOrdersRest,
        ICancelAllFuturesSymbolOrdersRest,
        IGetOpenFuturesOrdersRest,
        IGetClosedFuturesOrdersRest,
        IGetFuturesOrderTradesRest,
        IGetFuturesUserTradeHistoryRest,
        IPlaceFuturesTriggerOrderRest,
        IGetFuturesTriggerOrderRest,
        ICancelFuturesTriggerOrderRest
    {
    }
}
