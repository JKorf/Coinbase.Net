using CryptoExchange.Net.SharedApis;

namespace Coinbase.Net.Interfaces.Clients.GlobalDerivativesApi
{
    /// <summary>
    /// Shared WebSocket capabilities for Global Derivatives
    /// </summary>
    public interface ICoinbaseSocketClientGlobalDerivativesSharedApi :
        IGetOrderBookSocket,
        ISubscribeTickerSocket,
        ISubscribeBookTickerSocket,
        ISubscribeOrderBookSocket,
        ISubscribeIncrementalOrderBookSocket,
        ISubscribeMarkPriceSocket,
        ISubscribeIndexPriceSocket,
        ISubscribeFundingInfoSocket,
        ISubscribeKlinesSocket,
        ISubscribeTradesSocket,
        ISubscribeBalancesSocket,
        ISubscribePositionsSocket,
        ISubscribeUserTradesSocket,
        ISubscribeFuturesOrdersSocket,
        IPlaceFuturesOrderSocket,
        IEditFuturesOrderSocket,
        IEditFuturesOrderByClientOrderIdSocket,
        ICancelFuturesOrderSocket,
        ICancelFuturesOrderByClientOrderIdSocket,
        ICancelAllFuturesOrdersSocket,
        ICancelAllFuturesSymbolOrdersSocket
    {
    }
}
