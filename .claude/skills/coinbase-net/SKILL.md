---
name: coinbase-net
description: Implement or review Coinbase.Net Advanced Trade, Global Derivatives REST and WebSocket, Coinbase App account operations, Exchange market data, CDP authentication, Shared API integration, and dependency injection in .NET applications.
---
# Coinbase.Net

Install with `dotnet add package JKorf.Coinbase.Net`.

- Reuse `CoinbaseRestClient` and `CoinbaseSocketClient`, or use dependency injection. Use `AdvancedTradeApi` for spot and US derivatives, `GlobalDerivativesApi` on both clients for the derivatives gateway, and `ExchangeApi` for Coinbase Exchange market data.
- Private operations use `CoinbaseCredentials(keyName, ecPrivateKey)`, without a HMAC secret or passphrase. Preserve EC PEM newlines. Authentication is unavailable in the library's `netstandard2.0` build; use a compatible modern .NET or `netstandard2.1` asset for signing.
- Advanced Trade product IDs include `ETH-USD`. Gateway symbols include `BTC_USDC-PERPETUAL`. Discover actual instruments and use numeric gateway subaccount IDs for gateway subaccount operations.
- REST returns `HttpResult<T>` or `HttpResult`. Gateway WebSocket requests return `QueryResult<T>` and subscriptions return `WebSocketResult<UpdateSubscription>`. Check `Success` before reading `Data` and handle `Error` on failure. Response shapes vary: some methods return arrays and others wrap account, trade, or pagination data.
- Advanced Trade native order placement also exposes `Data.Success`. Check it before accessing `SuccessResponse.OrderId`; inspect `ErrorResponse` on rejection. The library generates a client-order ID when omitted; use an explicit ID when the workflow needs durable correlation. Gateway orders use `Label` for client correlation and return the exchange order ID in `Data.Order.OrderId` when an order is present.
- Keep the concrete socket client and unsubscribe successful subscriptions on shutdown. Advanced Trade socket candles are fixed at five minutes; use REST for other intervals.
- Use the chosen subclient's `SharedApi` and depend on the required capability interface. For gateway linear perpetuals, the DI aggregate exposes `GlobalDerivativesRest` and `GlobalDerivativesSocket`.

## References

- Read [API surfaces](references/api-surfaces.md) for routing, Shared API capabilities, symbol catalogs, quantities, and account/portfolio prerequisites.
- Read [usage](references/usage.md) for authentication, market/account reads, order results, subscriptions, Shared API V2, and DI snippets.
- Read [operational considerations](references/safety.md) for nested outcomes, submission recovery, derivatives, portfolios, and fund movements.

Checkout-only: [repository instructions](../../../AGENTS.md) and [complete examples](../../../Examples/ai-friendly/).
