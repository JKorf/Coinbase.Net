# Operational considerations

## Credentials and account scope

Coinbase credentials are an API key name and EC private key, without a HMAC secret or passphrase. Preserve PEM line breaks, keep key material outside source, and grant the permissions needed for the selected operations. Authentication in the `netstandard2.0` library build throws `PlatformNotSupportedException`; select a compatible asset for private requests.

Account UUIDs, Advanced Trade portfolio IDs, and numeric Global Derivatives subaccount IDs identify different scopes. Verify the account, portfolio, asset, and available balance for account-changing operations. Coinbase App deposits/withdrawals use account-specific routes under `AdvancedTradeApi.Account`.

## Order and cancellation outcomes

Advanced Trade native placement returns `CoinbaseOrderResult` with a nested `Success` flag. The library maps reported rejections to outer errors in many cases, but check both success layers before reading `SuccessResponse.OrderId`; use `ErrorResponse` when the nested result rejects the order.

`CancelOrdersAsync` returns individual `CoinbaseCancelResult` entries. After the outer request succeeds, inspect each item's `Success` and `ErrorMessage`. Single-order cancellation also checks its item result. Cancellation can race with a fill; reconcile executions and order state before assuming an order had no fills.

Global Derivatives placement returns `CoinbaseDerivativesOrderResult`. Check the outer result and the returned `Order` before reading `OrderId`. A placement result can also contain fills.

Limit orders can execute immediately when their price crosses the book. Select base `quantity` versus `quoteQuantity` deliberately for market orders. Use symbol price/quantity increments and minimums instead of hardcoded precision.

## Submission recovery

Advanced Trade generates a client-order ID when omitted. For the gateway, supply a label on native orders or a client order ID on Shared orders when you need durable correlation. Reconcile label lookups for the requested instrument before acting on the returned order. A timeout can occur after acceptance; reconcile orders, fills, or transactions before deciding to resubmit. A transient transport error does not make a repeated account-changing call safe. Handle bounded public-read retries separately from submission recovery.

## Derivatives and fund movements

Discover the current instrument and check its quantity and price increments. Global Derivatives Shared linear perpetual placement uses base-asset quantity. The native gateway also accepts contract quantities where documented. Advanced Trade Shared futures use contract quantities. For Advanced Trade Shared futures, market reduce-only requests use the close-position path. Global Derivatives order methods expose the gateway's reduce-only flag.

Portfolio transfers, gateway subaccount transfers, fiat deposits and withdrawals, crypto withdrawals, convert commitment, and address creation change funds or account state. Preserve account direction, payment method, asset, destination, network, and required memo/tag where the endpoint exposes them. Request acceptance is distinct from completed settlement.

The complete trading example gates live placement with `COINBASE_EXAMPLE_PLACE_ORDER=true`; that is sample configuration, not an exchange test-order endpoint.
