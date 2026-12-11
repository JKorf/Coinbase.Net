using Coinbase.Net.Interfaces.Clients.GlobalDerivativesApi;
using CryptoExchange.Net.SharedApis;
using System.Threading.Tasks;

namespace Coinbase.Net.Clients.GlobalDerivativesApi
{
    internal partial class CoinbaseSocketClientGlobalDerivativesSharedApi :
        SharedApiBase,
        ICoinbaseSocketClientGlobalDerivativesSharedApi
    {
        private readonly CoinbaseSocketClientGlobalDerivativesApi _api;

        private const string _exchangeName = "Coinbase";

        public override SharedClientInfo Discover() => SharedUtils.GetClientInfo(CoinbaseExchange.Metadata, this);

        public CoinbaseSocketClientGlobalDerivativesSharedApi(CoinbaseSocketClientGlobalDerivativesApi api)
            : base(
                SharedTransport.Socket,
                api,
                [TradingMode.PerpetualLinear],
                () => api.Authenticated,
                api.FormatSymbol)
        {
            _api = api;

            SetCapabilities(
                GetOrderBookOptions,
                SubscribeTickerOptions,
                SubscribeBookTickerOptions,
                SubscribeOrderBookOptions,
                SubscribeIncrementalOrderBookOptions,
                SubscribeMarkPriceOptions,
                SubscribeIndexPriceOptions,
                SubscribeFundingInfoOptions,
                SubscribeKlineOptions,
                SubscribeTradeOptions,
                SubscribeBalanceOptions,
                SubscribePositionOptions,
                SubscribeUserTradeOptions,
                SubscribeFuturesOrderOptions,
                PlaceFuturesOrderOptions,
                EditFuturesOrderOptions,
                EditFuturesOrderByClientOrderIdOptions,
                CancelFuturesOrderOptions,
                CancelFuturesOrderByClientOrderIdOptions,
                CancelAllFuturesOrdersOptions,
                CancelAllFuturesSymbolOrdersOptions);
        }

        public Task UnsubscribeAllAsync() => _api.UnsubscribeAllAsync();
    }
}
