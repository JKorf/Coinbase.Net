# API surfaces

## Client roots and symbols

`client` below is a `CoinbaseRestClient`; `socketClient` is a `CoinbaseSocketClient`.

| Surface | Purpose |
| --- | --- |
| `client.AdvancedTradeApi.ExchangeData` | Products, books, candles, trades, prices, assets, exchange rates |
| `client.AdvancedTradeApi.Account` | Accounts, portfolios, derivatives balances/settings, fees, key permissions, and Coinbase App payment/deposit/withdrawal operations |
| `client.AdvancedTradeApi.Trading` | Spot and US derivatives orders, fills, and positions |
| `client.GlobalDerivativesApi.Account` | Global Derivatives balances, subaccounts, margin, and transaction history |
| `client.GlobalDerivativesApi.Trading` | Global Derivatives orders, fills, positions, and combo trading |
| `client.GlobalDerivativesApi.ExchangeData` | Global Derivatives instruments, books, tickers, trades, candles, indexes, and funding |
| `socketClient.GlobalDerivativesApi.ExchangeData` | Global Derivatives public streams and order-book snapshots |
| `socketClient.GlobalDerivativesApi.Trading` | Global Derivatives order requests and user changes |
| `socketClient.GlobalDerivativesApi.Account` | Global Derivatives portfolio and isolated-margin portfolio streams |
| `client.ExchangeApi.ExchangeData` | Coinbase Exchange time, currencies, and products |
| `socketClient.AdvancedTradeApi` | Advanced Trade public and authenticated streams |
| `socketClient.ExchangeApi` | Coinbase Exchange public streams |

Advanced Trade product IDs include `ETH-USD`. Global Derivatives instruments include `BTC_USDC-PERPETUAL`. Discover symbols on the selected API. Coinbase App endpoints use account UUIDs under `AdvancedTradeApi.Account`, and Global Derivatives subaccount operations use numeric IDs.

## Advanced Trade Market Data REST

| User intent | Coinbase.Net member |
|---|---|
| Get server time | `client.AdvancedTradeApi.ExchangeData.GetServerTimeAsync()` |
| Get all products | `client.AdvancedTradeApi.ExchangeData.GetSymbolsAsync()` |
| Get spot products | `client.AdvancedTradeApi.ExchangeData.GetSymbolsAsync(SymbolType.Spot)` |
| Get futures products | `client.AdvancedTradeApi.ExchangeData.GetSymbolsAsync(SymbolType.Futures)` |
| Get selected products | `client.AdvancedTradeApi.ExchangeData.GetSymbolsAsync(symbols: new[] { "ETH-USD" })` |
| Get one product/ticker | `client.AdvancedTradeApi.ExchangeData.GetSymbolAsync("ETH-USD")` |
| Get order book | `client.AdvancedTradeApi.ExchangeData.GetOrderBookAsync("ETH-USD", limit: 50)` |
| Get klines/candles | `client.AdvancedTradeApi.ExchangeData.GetKlinesAsync("ETH-USD", KlineInterval.OneMinute)` |
| Get recent public trades | `client.AdvancedTradeApi.ExchangeData.GetTradeHistoryAsync("ETH-USD")` |
| Get best bid/ask for one product | `client.AdvancedTradeApi.ExchangeData.GetBookTickerAsync("ETH-USD")` |
| Get best bid/ask for multiple products | `client.AdvancedTradeApi.ExchangeData.GetBookTickersAsync(new[] { "ETH-USD", "BTC-USD" })` |
| Get fiat currencies | `client.AdvancedTradeApi.ExchangeData.GetFiatAssetsAsync()` |
| Get crypto currencies | `client.AdvancedTradeApi.ExchangeData.GetCryptoAssetsAsync()` |
| Get exchange rates | `client.AdvancedTradeApi.ExchangeData.GetExchangeRatesAsync("USD")` |
| Get Coinbase App buy prices | `client.AdvancedTradeApi.ExchangeData.GetBuyPriceAsync("ETH-USD")` |
| Get Coinbase App sell prices | `client.AdvancedTradeApi.ExchangeData.GetSellPriceAsync("ETH-USD")` |
| Get Coinbase App spot prices | `client.AdvancedTradeApi.ExchangeData.GetSpotPriceAsync("ETH-USD")` |

## Advanced Trade Account REST

| User intent | Coinbase.Net member |
|---|---|
| Get accounts and balances | `client.AdvancedTradeApi.Account.GetAccountsAsync(limit: 100)` |
| Get one account | `client.AdvancedTradeApi.Account.GetAccountAsync(accountId)` |
| Get portfolios | `client.AdvancedTradeApi.Account.GetPortfoliosAsync()` |
| Get portfolios by type | `client.AdvancedTradeApi.Account.GetPortfoliosAsync(PortfolioType.Default)` |
| Get portfolio breakdown | `client.AdvancedTradeApi.Account.GetPortfolioAsync(portfolioId)` |
| Create portfolio | `client.AdvancedTradeApi.Account.CreatePortfolioAsync(portfolioName)` |
| Edit portfolio | `client.AdvancedTradeApi.Account.EditPortfolioAsync(portfolioId, newName)` |
| Delete portfolio | `client.AdvancedTradeApi.Account.DeletePortfolioAsync(portfolioId)` |
| Move funds between portfolios | `client.AdvancedTradeApi.Account.TransferPortfolioFundsAsync(...)` |
| Get fee tier info | `client.AdvancedTradeApi.Account.GetFeeInfoAsync(SymbolType.Spot)` |
| Get API key permissions | `client.AdvancedTradeApi.Account.GetApiKeyInfoAsync()` |
| Get payment methods | `client.AdvancedTradeApi.Account.GetPaymentMethodsAsync()` |
| Get payment method | `client.AdvancedTradeApi.Account.GetPaymentMethodAsync(paymentMethodId)` |
| Create convert quote | `client.AdvancedTradeApi.Account.CreateConvertQuoteAsync(fromAsset, toAsset, quantity)` |
| Get convert trade | `client.AdvancedTradeApi.Account.GetConvertTradeAsync(tradeId, fromAsset, toAsset)` |
| Commit convert trade | `client.AdvancedTradeApi.Account.CommitConvertTradeAsync(tradeId, fromAsset, toAsset)` |

## Coinbase App Account REST

Coinbase App deposit, withdrawal, transaction, and address endpoints are exposed under `AdvancedTradeApi.Account`, not under a separate `AppApi` root.

| User intent | Coinbase.Net member |
|---|---|
| Get fiat deposits | `client.AdvancedTradeApi.Account.GetDepositsAsync(accountId)` |
| Get one fiat deposit | `client.AdvancedTradeApi.Account.GetDepositAsync(accountId, depositId)` |
| Deposit fiat | `client.AdvancedTradeApi.Account.DepositAsync(accountId, paymentId, asset, quantity)` |
| Get fiat withdrawals | `client.AdvancedTradeApi.Account.GetWithdrawalsAsync(accountId)` |
| Get one fiat withdrawal | `client.AdvancedTradeApi.Account.GetWithdrawalAsync(accountId, withdrawalId)` |
| Withdraw fiat | `client.AdvancedTradeApi.Account.WithdrawAsync(accountId, asset, quantity, paymentMethod)` |
| Get transactions | `client.AdvancedTradeApi.Account.GetTransactionsAsync(accountId)` |
| Get one transaction | `client.AdvancedTradeApi.Account.GetTransactionAsync(accountId, transactionId)` |
| Get address transactions | `client.AdvancedTradeApi.Account.GetAddressTransactionsAsync(accountId, addressId)` |
| Withdraw crypto | `client.AdvancedTradeApi.Account.WithdrawCryptoAsync(accountId, to, quantity, asset, ...)` |
| Create deposit address | `client.AdvancedTradeApi.Account.CreateDepositAddressAsync(accountId, name)` |
| Get deposit addresses | `client.AdvancedTradeApi.Account.GetDepositAddressesAsync(accountId)` |
| Get one deposit address | `client.AdvancedTradeApi.Account.GetDepositAddressAsync(accountId, addressId)` |

## US Derivatives Account REST

| User intent | Coinbase.Net member |
|---|---|
| Get futures balance summary | `client.AdvancedTradeApi.Account.GetFuturesBalanceSummaryAsync()` |
| Set futures intraday margin setting | `client.AdvancedTradeApi.Account.SetFuturesIntradayMarginSettingAsync(setting)` |
| Get futures intraday margin setting | `client.AdvancedTradeApi.Account.GetFuturesIntradayMarginSettingAsync()` |
| Get futures current margin window | `client.AdvancedTradeApi.Account.GetFuturesCurrentMarginWindowAsync(marginProfileType)` |

## Advanced Trade Trading REST

| User intent | Coinbase.Net member |
|---|---|
| Place limit order | `client.AdvancedTradeApi.Trading.PlaceOrderAsync("ETH-USD", OrderSide.Buy, NewOrderType.Limit, quantity: 0.01m, price: 2000m)` |
| Place market buy with quote amount | `client.AdvancedTradeApi.Trading.PlaceOrderAsync("ETH-USD", OrderSide.Buy, NewOrderType.Market, quoteQuantity: 50m)` |
| Place market sell with base amount | `client.AdvancedTradeApi.Trading.PlaceOrderAsync("ETH-USD", OrderSide.Sell, NewOrderType.Market, quantity: 0.01m)` |
| Place post-only limit order | `client.AdvancedTradeApi.Trading.PlaceOrderAsync(..., postOnly: true)` |
| Place stop order | `client.AdvancedTradeApi.Trading.PlaceOrderAsync(..., stopPrice: price, stopDirection: StopDirection.StopUp)` |
| Cancel one order | `client.AdvancedTradeApi.Trading.CancelOrderAsync(orderId)` |
| Cancel multiple orders | `client.AdvancedTradeApi.Trading.CancelOrdersAsync(orderIds)` |
| Edit order | `client.AdvancedTradeApi.Trading.EditOrderAsync(orderId, price, quantity)` |
| Get one order | `client.AdvancedTradeApi.Trading.GetOrderAsync(orderId)` |
| Get orders | `client.AdvancedTradeApi.Trading.GetOrdersAsync(...)` |
| Get open orders for product | `client.AdvancedTradeApi.Trading.GetOrdersAsync(symbols: new[] { "ETH-USD" }, orderStatus: new[] { OrderStatus.Open })` |
| Get fills/user trades | `client.AdvancedTradeApi.Trading.GetUserTradesAsync(symbols: new[] { "ETH-USD" })` |
| Close position | `client.AdvancedTradeApi.Trading.ClosePositionAsync(symbol, quantity)` |
| Get futures positions | `client.AdvancedTradeApi.Trading.GetFuturesPositionsAsync()` |
| Get one futures position | `client.AdvancedTradeApi.Trading.GetFuturesPositionAsync(symbol)` |

For order placement, check both `result.Success` and `result.Data.Success` before reading `SuccessResponse`.

## Global Derivatives REST

Use Coinbase CDP credentials with `CoinbaseRestClient.GlobalDerivativesApi`. The client exchanges a CDP JWT for a gateway access token. Use instrument names such as `BTC_USDC-PERPETUAL` and numeric gateway subaccount IDs. Use `AdvancedTradeApi.Account.TransferPortfolioFundsAsync` for Coinbase portfolio funding. See the [Coinbase gateway authentication reference](https://docs.cdp.coinbase.com/api-reference/coinbase-deribit-app-api/rest-api/authentication/post-publicauth).

| User intent | Coinbase.Net member |
|---|---|
| List futures instruments | `client.GlobalDerivativesApi.ExchangeData.GetSymbolsAsync("USDC", CoinbaseDerivativesSymbolKind.Future)` |
| Get a ticker | `client.GlobalDerivativesApi.ExchangeData.GetTickerAsync("BTC_USDC-PERPETUAL")` |
| Get an order book | `client.GlobalDerivativesApi.ExchangeData.GetOrderBookAsync("BTC_USDC-PERPETUAL", depth: 10)` |
| Submit a limit buy | `client.GlobalDerivativesApi.Trading.PlaceBuyOrderAsync(symbol, quantity: quantity, orderType: CoinbaseDerivativesOrderType.Limit, price: price)` |
| Cancel an order | `client.GlobalDerivativesApi.Trading.CancelOrderAsync(orderId)` |
| Get historical funding rates | `client.GlobalDerivativesApi.ExchangeData.GetFundingRateHistoryAsync(symbol, startTime, endTime)` |
| Get leverage for an instrument | `client.GlobalDerivativesApi.Account.GetLeverageAsync(symbol)` |
| Set leverage for an instrument | `client.GlobalDerivativesApi.Trading.SetLeverageAsync(symbol, leverage)` |
| Get a per-asset account summary | `client.GlobalDerivativesApi.Account.GetAccountSummaryAsync("USDC")` |
| Get account and balance summaries | `client.GlobalDerivativesApi.Account.GetAccountSummariesAsync()` |
| Preview a margin model change | `client.GlobalDerivativesApi.Account.ChangeMarginModelAsync(CoinbaseDerivativesMarginModel.CrossStandard, dryRun: true)` |
| Transfer funds to a subaccount | `client.GlobalDerivativesApi.Account.TransferBetweenSubaccountsAsync(asset, quantity, destinationId, nonce: nonce)` |
| Get open derivatives positions | `client.GlobalDerivativesApi.Trading.GetPositionsAsync()` |
| Get the position for one instrument | `client.GlobalDerivativesApi.Trading.GetPositionAsync("BTC_USDC-PERPETUAL")` |

## Coinbase Exchange REST

| User intent | Coinbase.Net member |
|---|---|
| Get Exchange API server time | `client.ExchangeApi.ExchangeData.GetServerTimeAsync()` |
| Get Exchange API currencies | `client.ExchangeApi.ExchangeData.GetAssetsAsync()` |
| Get Exchange API products | `client.ExchangeApi.ExchangeData.GetSymbolsAsync()` |

## Advanced Trade WebSocket

| User intent | Coinbase.Net member |
|---|---|
| Subscribe heartbeats | `socketClient.AdvancedTradeApi.SubscribeToHeartbeatUpdatesAsync(handler)` |
| Subscribe trades for one product | `socketClient.AdvancedTradeApi.SubscribeToTradeUpdatesAsync("ETH-USD", handler)` |
| Subscribe trades for many products | `socketClient.AdvancedTradeApi.SubscribeToTradeUpdatesAsync(symbols, handler)` |
| Subscribe 5-minute candles for one product | `socketClient.AdvancedTradeApi.SubscribeToKlineUpdatesAsync("ETH-USD", handler)` |
| Subscribe 5-minute candles for many products | `socketClient.AdvancedTradeApi.SubscribeToKlineUpdatesAsync(symbols, handler)` |
| Subscribe ticker updates | `socketClient.AdvancedTradeApi.SubscribeToTickerUpdatesAsync("ETH-USD", handler)` |
| Subscribe batched ticker updates | `socketClient.AdvancedTradeApi.SubscribeToBatchedTickerUpdatesAsync("ETH-USD", handler)` |
| Subscribe product/status updates | `socketClient.AdvancedTradeApi.SubscribeToSymbolUpdatesAsync("ETH-USD", handler)` |
| Subscribe order book updates | `socketClient.AdvancedTradeApi.SubscribeToOrderBookUpdatesAsync("ETH-USD", handler)` |
| Subscribe user order/position updates | `socketClient.AdvancedTradeApi.SubscribeToUserUpdatesAsync(handler)` |
| Subscribe futures balance updates | `socketClient.AdvancedTradeApi.SubscribeToFuturesBalanceUpdatesAsync(handler)` |

Advanced Trade kline WebSocket updates are always 5-minute candles; use REST `GetKlinesAsync` when a specific interval is needed.

## Coinbase Exchange WebSocket

| User intent | Coinbase.Net member |
|---|---|
| Subscribe Exchange heartbeat | `socketClient.ExchangeApi.SubscribeToHeartbeatUpdatesAsync("ETH-USD", handler)` |
| Subscribe Exchange status/product updates | `socketClient.ExchangeApi.SubscribeToExchangeInfoUpdatesAsync(handler)` |
| Subscribe Exchange ticker | `socketClient.ExchangeApi.SubscribeToTickerUpdatesAsync("ETH-USD", handler)` |
| Subscribe Exchange ticker for many products | `socketClient.ExchangeApi.SubscribeToTickerUpdatesAsync(symbols, handler)` |
| Subscribe Exchange batched ticker | `socketClient.ExchangeApi.SubscribeToBatchedTickerUpdatesAsync("ETH-USD", handler)` |
| Subscribe Exchange level2 order book | `socketClient.ExchangeApi.SubscribeToOrderBookUpdatesAsync("ETH-USD", onSnapshot, onUpdate)` |

## Global Derivatives WebSocket

Use gateway symbols such as `BTC_USDC-PERPETUAL`. Private streams and order requests require credentials on the socket client. The client handles gateway authentication on the connection. For channel details, see the [Coinbase WebSocket specification](https://docs.cdp.coinbase.com/api-reference/coinbase-deribit-app-api/adv-starbase-asyncapi.json).

| User intent | Coinbase.Net member |
| --- | --- |
| Subscribe to tickers | `socketClient.GlobalDerivativesApi.ExchangeData.SubscribeToTickerUpdatesAsync(symbol, handler)` |
| Subscribe to best bid and ask | `socketClient.GlobalDerivativesApi.ExchangeData.SubscribeToQuoteUpdatesAsync(symbol, handler)` |
| Subscribe to incremental book updates | `socketClient.GlobalDerivativesApi.ExchangeData.SubscribeToOrderBookUpdatesAsync(symbol, handler)` |
| Get an order book snapshot | `socketClient.GlobalDerivativesApi.ExchangeData.GetOrderBookAsync(symbol, depth: 10)` |
| Subscribe to candles | `socketClient.GlobalDerivativesApi.ExchangeData.SubscribeToKlineUpdatesAsync(symbol, CoinbaseDerivativesKlineInterval.OneMinute, handler)` |
| Subscribe to orders, fills, and positions | `socketClient.GlobalDerivativesApi.Trading.SubscribeToUserChangesUpdatesAsync(symbol, handler)` |
| Subscribe to isolated-margin user changes | `socketClient.GlobalDerivativesApi.Trading.SubscribeToIsolatedUserChangesUpdatesAsync(symbol, handler)` |
| Subscribe to portfolio balances and margin | `socketClient.GlobalDerivativesApi.Account.SubscribeToPortfolioUpdatesAsync("USDC", handler)` |
| Subscribe to isolated portfolios | `socketClient.GlobalDerivativesApi.Account.SubscribeToIsolatedPortfolioUpdatesAsync("USDC", handler)` |
| Submit a limit buy | `socketClient.GlobalDerivativesApi.Trading.PlaceBuyOrderAsync(symbol, quantity: quantity, orderType: CoinbaseDerivativesOrderType.Limit, price: price)` |
| Edit or cancel an order | `socketClient.GlobalDerivativesApi.Trading.EditOrderAsync(orderId, quantity: quantity, price: price)` or `CancelOrderAsync(orderId)` |

Gateway book updates carry sequence numbers. Candlestick streams accept a `CoinbaseDerivativesKlineInterval`.

## Shared API V2

Use `client.AdvancedTradeApi.SharedApi` for Advanced Trade REST and `socketClient.AdvancedTradeApi.SharedApi` for Advanced Trade streams. Use `client.GlobalDerivativesApi.SharedApi` for Global Derivatives linear perpetuals. It exposes market data, balances, positions, fees, ledger, leverage, funding, orders, and fills. The DI aggregate `ICoinbaseSharedApiClient` exposes `AdvancedTradeRest`, `GlobalDerivativesRest`, `AdvancedTradeSocket`, and `GlobalDerivativesSocket`.

| Intent | Representative capabilities |
| --- | --- |
| Symbols, ticker, and book ticker | `IGetSpotSymbolsRest`, `IGetFuturesSymbolsRest`, `IGetTickerRest`, `IGetAllTickersRest`, `IGetBookTickerRest` |
| Books, trades, and candles | `IGetOrderBookRest`, `IGetRecentTradesRest`, `IGetTradeHistoryRest`, `IGetKlinesRest` |
| Assets, balances, and fees | `IGetAllAssetsRest`, `IGetAssetRest`, `IGetBalancesRest`, `IGetFeesRest` |
| Deposits and withdrawals | `IGetDepositAddressesRest`, `IGetDepositHistoryRest`, `IGetWithdrawalHistoryRest`, `IWithdrawRest` |
| Spot orders | `IPlaceSpotOrderRest`, `IGetSpotOrderRest`, `IGetOpenSpotOrdersRest`, `ICancelSpotOrderRest`, history/trade and trigger-order capabilities |
| Futures orders and positions | `IPlaceFuturesOrderRest`, `IGetFuturesOrderRest`, `IGetOpenFuturesOrdersRest`, `ICancelFuturesOrderRest`, `IGetPositionsRest`, `ICloseFullPositionRest`, history/trade and trigger-order capabilities |
| Public socket streams | `ISubscribeKlinesSocket`, `ISubscribeTickerSocket`, `ISubscribeTradesSocket` |
| Private socket streams | `ISubscribeSpotOrdersSocket`, `ISubscribeFuturesOrdersSocket`, `ISubscribePositionsSocket` |

The Global Derivatives Shared WebSocket surface covers order book snapshots (`IGetOrderBookSocket`), snapshot and incremental book streams (`ISubscribeOrderBookSocket` and `ISubscribeIncrementalOrderBookSocket`), market data, balances, positions, fills, and order updates. It also exposes futures placement, editing, and cancellation through `IPlaceFuturesOrderSocket`, `IEditFuturesOrderSocket`, and `ICancelFuturesOrderSocket` and their supported variants.

For dynamic selection, call the aggregate's `GetCapability` with a typed descriptor such as `SharedCapabilities.Tickers.GetTicker.Rest` and the required trading mode. Check for a missing match before accessing `Capability` and `Options`. Use `GetCapabilities` for matching implementations and `Discover()` for operation metadata. With multiple exchanges registered, resolve `IEnumerable<TCapability>` and select by exchange and supported mode.

### Catalogs, quantities, and prerequisites

Use `IGetSpotSymbolsRest.GetSpotSymbolsAsync(new GetSymbolsRequest())` and `IGetFuturesSymbolsRest.GetFuturesSymbolsAsync(new GetSymbolsRequest())`. After a successful request, read `SpotSymbolCatalog` or `FuturesSymbolCatalog`. Requests support base/quote asset type and subtype filters; results provide `DisplayName`, trading constraints, and classifications (`Crypto`, `Fiat`, `TradFi`; applicable `StableCoin`, `Equity`, `Commodity` subtypes). Shared trading modes include spot, perpetual linear, and delivery linear as supported by the chosen operation. For expiring US futures, select the Advanced Trade Shared API and request `TradingMode.DeliveryLinear`. The Global Derivatives Shared surface supports `TradingMode.PerpetualLinear`. A successful catalog population does not imply every product family was fetched. Follow the account endpoint's pagination cursor when collecting all accounts.

Quantity-bearing shared models use `SharedOrderQuantity`. Spot limit orders and market sells use base quantity; spot market buys support base or quote quantities. Advanced Trade Shared futures placement uses `QuantityInContracts`. Global Derivatives Shared futures placement uses `SharedQuantity.Base(quantity)`. Shared order books report `SharedQuantityType.BaseAsset`. Inspect each capability's quantity options rather than assuming order-book and order quantities have the same units.

Select `GlobalDerivativesRest` or `GlobalDerivativesSocket` on the DI aggregate to explicitly target the gateway for capabilities shared with Advanced Trade. Deposit/address/withdrawal workflows can accept `AccountId`; when the library cannot resolve the asset account, provide it explicitly. Read the selected capability's exchange parameter rules rather than substituting a portfolio ID for an account ID.

Advanced Trade Shared futures placement does not support `PositionSide`, inline `StopLossPrice`, or inline `TakeProfitPrice`. Reduce-only futures placement is supported through the market close-position path; non-market reduce-only requests are rejected. Use the native endpoints for Coinbase-specific order configurations and portfolio operations.

Shared REST returns `HttpResult<T>` or `HttpResult`. Gateway socket requests return `QueryResult<T>` or `QueryResult`, and subscriptions return `WebSocketResult<UpdateSubscription>`. Symbol catalog helpers can return `ExchangeCallResult<T>`.

## Environments and source navigation

`CoinbaseEnvironment.Live` is the built-in environment. `CreateCustom` requires Advanced Trade REST, Exchange REST, Advanced Trade public/private socket, and Exchange public socket addresses. The Global Derivatives overload also accepts gateway REST and public/private WebSocket base addresses. Supply the WebSocket base addresses without the `/ws/api/v2` path.

Checkout-only: [public interfaces](../../../../Coinbase.Net/Interfaces/Clients/), [authentication provider](../../../../Coinbase.Net/CoinbaseAuthenticationProvider.cs), [local order books](../../../../Coinbase.Net/SymbolOrderBooks/), and [tracker factory](../../../../Coinbase.Net/CoinbaseTrackerFactory.cs).
