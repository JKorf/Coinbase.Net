#nullable enable

using Coinbase.Net.Clients;
using Coinbase.Net.Enums;
using Coinbase.Net.Interfaces.Clients;
using Coinbase.Net.Objects.Options;
using CryptoExchange.Net.Authentication;
using CryptoExchange.Net.Objects;
using CryptoExchange.Net.Objects.Errors;
using CryptoExchange.Net.SharedApis;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace Coinbase.Net.UnitTests
{
    [TestFixture]
    public class GlobalDerivativesRequestTests
    {
        private const string _symbol = "BTC_USDC-PERPETUAL";

        [Test]
        public async Task ValidateReplacementRequests()
        {
            using var handler = new GatewayHandler(
                new("public/auth", null, """{"access_token":"test-access","expires_in":900}"""),
                new("private/get_account_summary", """{"currency":"USDC","extended":true,"subaccount_id":7}""", """{"currency":"USDC","balance":1000,"margin_model":"cross_sm"}"""),
                new("private/get_account_summaries", """{"extended":false,"include_isolated":true,"subaccount_id":7}""", """{"summaries":[{"currency":"USDC","balance":1000}],"isolated_account_summaries":[{"id":7,"summaries":[{"currency":"USDC","balance":50}]}]}"""),
                new("private/get_position", """{"instrument_name":"BTC_USDC-PERPETUAL","include_isolated":true}""", """{"instrument_name":"BTC_USDC-PERPETUAL","direction":"buy","kind":"future","size":0.001}"""),
                new("private/get_positions", """{"currency":"USDC","kind":"future","subaccount_id":7,"include_isolated":false}""", """[{"instrument_name":"BTC_USDC-PERPETUAL","direction":"sell","kind":"future","size":-0.002}]"""),
                new("private/change_margin_model", """{"margin_model":"cross_pm","dry_run":true,"user_id":7}""", """[{"currency":"USDC","new_state":{"available_balance":51},"old_state":{"available_balance":49}}]"""),
                new("private/submit_transfer_between_subaccounts", """{"currency":"USDC","amount":2.5,"destination":7,"source":42,"nonce":"transfer-test-1"}""", """{"currency":"USDC","amount":2.5,"direction":"payment","state":"confirmed","type":"subaccount","id":123,"created_timestamp":1735689600000,"updated_timestamp":1735689600000,"other_side":"Example","nonce":"transfer-test-1"}"""));

            using var httpClient = new HttpClient(handler);
            using var client = CreateClient(httpClient);
            var gateway = client.GlobalDerivativesApi;

            var summary = Data(await gateway.Account.GetAccountSummaryAsync("USDC", 7, true));
            Assert.That(summary.Balance, Is.EqualTo(1000m));
            Assert.That(summary.MarginModel, Is.EqualTo(CoinbaseDerivativesMarginModel.CrossStandard));

            var summaries = Data(await gateway.Account.GetAccountSummariesAsync(7, false, true));
            Assert.That(summaries.Summaries[0].Asset, Is.EqualTo("USDC"));
            Assert.That(summaries.IsolatedAccountSummaries![0].Id, Is.EqualTo(7));
            Assert.That(summaries.IsolatedAccountSummaries[0].Summaries[0].Balance, Is.EqualTo(50m));

            var position = Data(await gateway.Trading.GetPositionAsync(_symbol, true));
            Assert.That(position.Direction, Is.EqualTo(CoinbaseDerivativesPositionDirection.Long));
            Assert.That(position.Quantity, Is.EqualTo(0.001m));

            var positions = Data(await gateway.Trading.GetPositionsAsync("USDC", CoinbaseDerivativesInstrumentKind.Future, 7, false));
            Assert.That(positions[0].Direction, Is.EqualTo(CoinbaseDerivativesPositionDirection.Short));

            var margin = Data(await gateway.Account.ChangeMarginModelAsync(CoinbaseDerivativesMarginModel.CrossPortfolio, 7, true));
            Assert.That(margin[0].NewState.AvailableBalance, Is.EqualTo(51m));

            var transfer = Data(await gateway.Account.TransferBetweenSubaccountsAsync("USDC", 2.5m, 7, 42, "transfer-test-1"));
            Assert.That(transfer.Quantity, Is.EqualTo(2.5m));
            Assert.That(transfer.Direction, Is.EqualTo(CoinbaseDerivativesTransferDirection.Payment));
            Assert.That(transfer.CreateTime, Is.EqualTo(new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc)));
            Assert.That(handler.Remaining, Is.Zero);
        }

        [Test]
        public async Task PublicGatewayRequestsUseTheObservedResponseShapes()
        {
            using var handler = new GatewayHandler(
                new("public/get_time", "{}", "1735689600000"),
                new(
                    "public/get_tradingview_chart_data",
                    null,
                    """{"status":"ok","ticks":[1735689600000],"open":[50000],"close":[50001]}""",
                    Query: "?end_timestamp=1735693200000&instrument_name=BTC_USDC-PERPETUAL&resolution=60&start_timestamp=1735689600000"),
                new("public/get_order_book", """{"instrument_name":"BTC_USDC-PERPETUAL","depth":5}""",
                    """{"instrument_name":"BTC_USDC-PERPETUAL","bids":[[50000,0.001]],"asks":[[50001,0.002]]}"""),
                new("public/get_index_chart_data", """{"index_name":"btc_usdc","range":"1d"}""", """[[1735689600000,50000]]"""),
                new("public/get_supported_index_names", "{}", """["btc_usdc"]"""),
                new("public/get_index_price_names", "{}", """["btc_usdc"]"""),
                new("public/get_index_price_names", """{"extended":true}""", """[{"name":"btc_usdc","future_combo_creation_enabled":true}]"""),
                new("public/get_expirations", """{"currency":"USDC","kind":"future"}""", """{"usdc":{"future":["27MAR26","PERPETUAL"]}}"""),
                new("public/get_historical_volatility", """{"currency":"BTC"}""", """[[1735689600000,67.5]]"""),
                new("public/get_funding_rate_value", """{"instrument_name":"BTC_USDC-PERPETUAL","start_timestamp":1735689600000,"end_timestamp":1735693200000}""", "0"));

            using var httpClient = new HttpClient(handler);
            using var client = new CoinbaseRestClient(httpClient, null, Options.Create(new CoinbaseRestOptions()));
            var marketData = client.GlobalDerivativesApi.ExchangeData;
            var timestamp = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc);

            Assert.That(Data(await marketData.GetServerTimeAsync()), Is.EqualTo(timestamp));
            var candles = Data(await marketData.GetKlineDataAsync(
                _symbol,
                CoinbaseDerivativesKlineInterval.OneHour,
                timestamp,
                timestamp.AddHours(1)));
            Assert.That(candles.Ticks, Is.EqualTo(new[] { timestamp }));
            Assert.That(candles.Close, Is.EqualTo(new[] { 50001m }));
            var book = Data(await marketData.GetOrderBookAsync(_symbol, depth: 5));
            Assert.That(book.Bids[0].Quantity, Is.EqualTo(0.001m));
            Assert.That(book.Asks[0].Price, Is.EqualTo(50001m));
            var index = Data(await marketData.GetIndexChartDataAsync("btc_usdc", CoinbaseDerivativesIndexChartRange.OneDay))[0];
            Assert.That(index.Timestamp, Is.EqualTo(timestamp));
            Assert.That(index.Price, Is.EqualTo(50000m));
            Assert.That(Data(await marketData.GetSupportedIndexNamesAsync()), Is.EqualTo(new[] { "btc_usdc" }));
            Assert.That(Data(await marketData.GetIndexPriceNamesAsync()), Is.EqualTo(new[] { "btc_usdc" }));
            Assert.That(Data(await marketData.GetIndexPriceDetailsAsync())[0].FutureComboCreationEnabled, Is.True);
            Assert.That(Data(await marketData.GetExpirationsAsync("USDC", CoinbaseDerivativesExpirationKind.Future)).ByAssetOrPair["usdc"].Futures,
                Is.EqualTo(new[] { "27MAR26", "PERPETUAL" }));
            var volatility = Data(await marketData.GetHistoricalVolatilityAsync("BTC"))[0];
            Assert.That(volatility.Timestamp, Is.EqualTo(timestamp));
            Assert.That(volatility.Value, Is.EqualTo(67.5m));
            Assert.That(Data(await marketData.GetFundingRateAsync(_symbol, timestamp, timestamp.AddHours(1))), Is.Zero);
            Assert.That(handler.Remaining, Is.Zero);
        }

        [Test]
        public async Task GatewayTradingRequestsUseTypedParametersAndResults()
        {
            using var handler = new GatewayHandler(
                new("public/auth", null, """{"access_token":"test-access","expires_in":900}"""),
                new("private/buy", """{"instrument_name":"BTC_USDC-PERPETUAL","amount":0.001,"type":"limit","price":50000,"post_only":true,"time_in_force":"good_til_cancelled"}""",
                    """{"order":{"order_id":"example-order","instrument_name":"BTC_USDC-PERPETUAL","order_state":"open","amount":0.001,"price":50000},"trades":[]}"""),
                new("private/get_order_history_by_instrument", """{"instrument_name":"BTC_USDC-PERPETUAL","with_continuation":true,"count":5}""",
                    """{"orders":[{"order_id":"example-order","instrument_name":"BTC_USDC-PERPETUAL"}],"continuation":"next"}"""),
                new("private/cancel_all_by_kind_or_type", """{"currency":["BTC","USDC"],"kind":"future"}""", "2"),
                new("private/cancel_all", """{"detailed":true}""", """[{"order":{"order_id":"example-order","instrument_name":"BTC_USDC-PERPETUAL"}}]"""),
                new("private/set_leverage", """{"instrument_name":"BTC_USDC-PERPETUAL","leverage":5}""", "null"));

            using var httpClient = new HttpClient(handler);
            using var client = CreateClient(httpClient);
            var trading = client.GlobalDerivativesApi.Trading;

            var order = Data(await trading.PlaceBuyOrderAsync(
                _symbol,
                quantity: 0.001m,
                orderType: CoinbaseDerivativesOrderType.Limit,
                price: 50000m,
                timeInForce: CoinbaseDerivativesTimeInForce.GoodTillCanceled,
                postOnly: true));
            Assert.That(order.Order?.OrderId, Is.EqualTo("example-order"));

            var history = Data(await trading.GetOrderHistoryAsync(_symbol, withContinuation: true, limit: 5));
            Assert.That(history.Orders[0].OrderId, Is.EqualTo("example-order"));
            Assert.That(history.Continuation, Is.EqualTo("next"));
            Assert.That(Data(await trading.CancelAllOrdersByKindOrTypeAsync(["BTC", "USDC"], CoinbaseDerivativesTradeSymbolKind.Future)).CanceledCount, Is.EqualTo(2));
            Assert.That(Data(await trading.CancelAllOrdersAsync(detailed: true)).Reports![0].Order?.OrderId, Is.EqualTo("example-order"));
            Assert.That(Data(await trading.SetLeverageAsync(_symbol, 5)), Is.Null);
            Assert.That(handler.Remaining, Is.Zero);
        }

        [TestCase("""{"instrument_name":"BTC_USDC-PERPETUAL","leverage":null,"max_leverage":50}""", 1)]
        [TestCase("""[{"instrument_name":"BTC_USDC-PERPETUAL","leverage":null,"max_leverage":50}]""", 1)]
        [TestCase("{}", 0)]
        [TestCase("[]", 0)]
        public async Task GetLeverageNormalizesGatewayResponse(string payload, int count)
        {
            using var handler = new GatewayHandler(
                new("public/auth", null, """{"access_token":"test-access","expires_in":900}"""),
                new("private/get_leverage", """{"instrument_name":"BTC_USDC-PERPETUAL"}""", payload));

            using var httpClient = new HttpClient(handler);
            using var client = CreateClient(httpClient);
            var result = Data(await client.GlobalDerivativesApi.Account.GetLeverageAsync(_symbol));

            Assert.That(result, Has.Length.EqualTo(count));
            if (count > 0)
            {
                Assert.That(result[0].Symbol, Is.EqualTo(_symbol));
                Assert.That(result[0].Leverage, Is.Null);
                Assert.That(result[0].MaxLeverage, Is.EqualTo(50m));
            }
        }

        [Test]
        public async Task GetLeverageReturnsAnErrorForMalformedResponse()
        {
            using var handler = new GatewayHandler(
                new("public/auth", null, """{"access_token":"test-access","expires_in":900}"""),
                new("private/get_leverage", "{}", """{"leverage":5}"""));

            using var httpClient = new HttpClient(handler);
            using var client = CreateClient(httpClient);
            var result = await client.GlobalDerivativesApi.Account.GetLeverageAsync();

            Assert.That(result.Error?.ErrorType, Is.EqualTo(ErrorType.DeserializationFailed));
        }

        [Test]
        public async Task RefreshesRejectedTokenAndReturnsRpcErrors()
        {
            using var handler = new GatewayHandler(
                new("public/auth", null, """{"access_token":"test-access","expires_in":900}"""),
                new("private/get_positions", "{}", """{"code":13009,"message":"unauthorized"}""", Error: true, StatusCode: HttpStatusCode.Unauthorized),
                new("public/auth", null, """{"access_token":"refreshed-access","expires_in":900}"""),
                new("private/get_positions", "{}", "[]", AccessToken: "refreshed-access"),
                new("private/get_position", """{"instrument_name":"INVALID"}""", """{"code":-32602,"message":"Invalid params"}""", Error: true, AccessToken: "refreshed-access"));

            using var httpClient = new HttpClient(handler);
            using var client = CreateClient(httpClient);
            Assert.That(Data(await client.GlobalDerivativesApi.Trading.GetPositionsAsync()), Is.Empty);

            var result = await client.GlobalDerivativesApi.Trading.GetPositionAsync("INVALID");
            Assert.That(result.Error?.ErrorType, Is.EqualTo(ErrorType.InvalidParameter));
            Assert.That(result.Error?.Code, Is.EqualTo(-32602));
            Assert.That(result.RequestHeaders?.Authorization, Is.Null);
            Assert.That(handler.Remaining, Is.Zero);
        }

        [Test]
        public async Task SharedPerpetualBalancesAndPositionsUseGlobalDerivatives()
        {
            using var handler = new GatewayHandler(
                new("public/auth", null, """{"access_token":"test-access","expires_in":900}"""),
                new("private/get_account_summaries", "{}", """{"summaries":[{"currency":"USDC","balance":1000,"available_withdrawal_funds":800}]}"""),
                new("private/get_positions", """{"kind":"future"}""", """[{"instrument_name":"BTC_USDC-PERPETUAL","direction":"sell","kind":"future","size":-0.002},{"instrument_name":"ETH_USDC-PERPETUAL","direction":"buy","kind":"future","size":1}]"""));

            using var httpClient = new HttpClient(handler);
            using var client = CreateClient(httpClient);
            var shared = client.GlobalDerivativesApi.SharedApi;

            var balances = Data(await shared.GetBalancesAsync(new GetBalancesRequest(TradingMode.PerpetualLinear), default));
            Assert.That(balances, Has.Length.EqualTo(1));
            Assert.That(balances[0].Asset, Is.EqualTo("USDC"));

            var positions = Data(await shared.GetPositionsAsync(
                new GetPositionsRequest(new SharedSymbol(TradingMode.PerpetualLinear, "BTC", "USDC")),
                default));
            Assert.That(positions, Has.Length.EqualTo(1));
            Assert.That(positions[0].PositionSide, Is.EqualTo(SharedPositionSide.Short));
            Assert.That(positions[0].PositionMode, Is.EqualTo(SharedPositionMode.OneWay));
            Assert.That(handler.Remaining, Is.Zero);
        }


        [Test]
        public async Task SharedGatewayMarketDataMapsLinearPerpetuals()
        {
            using var handler = new GatewayHandler(
                new(
                    "public/get_instruments",
                    """{"currency":"any","kind":"future"}""",
                    """[{"instrument_name":"BTC_USDC-PERPETUAL","base_currency":"BTC","quote_currency":"USDC","underlying_type":"crypto","instrument_type":"linear","kind":"future","is_active":true,"tick_size_steps":[]},{"instrument_name":"BTC-PERPETUAL","base_currency":"BTC","quote_currency":"USD","instrument_type":"reversed","kind":"future","is_active":true}]"""),
                new(
                    "public/get_instruments",
                    """{"currency":"any","kind":"future"}""",
                    """[{"instrument_name":"BTC_USDC-PERPETUAL","base_currency":"BTC","quote_currency":"USDC","settlement_currency":"USDC","instrument_type":"linear","kind":"future","is_active":true}]"""),
                new(
                    "public/tickers_by_currency",
                    """{"currency":"USDC","kind":"future"}""",
                    """[{"instrument_name":"BTC_USDC-PERPETUAL","last_price":50001,"mark_price":50000.5,"index_price":50000,"stats":{"volume":1.25,"volume_notional":62500,"volume_usd":62400}},{"instrument_name":"BTC_USDC-25DEC26","last_price":50100}]"""),
                new(
                    "public/get_order_book",
                    """{"instrument_name":"BTC_USDC-PERPETUAL","depth":5}""",
                    """{"instrument_name":"BTC_USDC-PERPETUAL","change_id":42,"asks":[[50001,0.2]],"bids":[[50000,0.1]]}"""),
                new(
                    "public/get_tradingview_chart_data",
                    null,
                    """{"status":"ok","ticks":[1735689600000],"open":[50000],"high":[50002],"low":[49999],"close":[50001],"volume":[1.25],"cost":[62500]}""",
                    Query: "?end_timestamp=1735693200000&instrument_name=BTC_USDC-PERPETUAL&resolution=60&start_timestamp=1735689600000"),
                new(
                    "public/get_funding_rate_history",
                    """{"instrument_name":"BTC_USDC-PERPETUAL","start_timestamp":1735691400000,"end_timestamp":1735695000000}""",
                    """[{"timestamp":1735693200000,"interest_8h":0.0001}]"""));

            using var httpClient = new HttpClient(handler);
            using var client = new CoinbaseRestClient(httpClient, null, Options.Create(new CoinbaseRestOptions()));
            var shared = client.GlobalDerivativesApi.SharedApi;
            var symbol = new SharedSymbol(TradingMode.PerpetualLinear, "BTC", "USDC");
            var timestamp = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc);

            var instruments = Data(await shared.GetFuturesSymbolsAsync(new GetSymbolsRequest(TradingMode.PerpetualLinear), default));
            Assert.That(instruments, Has.Length.EqualTo(1));
            Assert.That(instruments[0].Name, Is.EqualTo(_symbol));
            Assert.That(instruments[0].BaseAssetType, Is.EqualTo(SharedAssetType.Crypto));
            Assert.That(instruments[0].QuoteAssetSubType, Is.EqualTo(SharedAssetSubType.StableCoin));

            var tickers = Data(await shared.GetAllTickersAsync(new GetTickersRequest(TradingMode.PerpetualLinear), default));
            Assert.That(tickers, Has.Length.EqualTo(1));
            Assert.That(tickers[0].Symbol, Is.EqualTo(_symbol));
            Assert.That(tickers[0].Volumes.QuantityInQuoteAsset, Is.EqualTo(62500m));
            Assert.That(((SharedFuturesTicker)tickers[0]).IndexPrice, Is.EqualTo(50000m));

            var orderBook = Data(await shared.GetOrderBookAsync(new GetOrderBookRequest(symbol, 5), default));
            Assert.That(orderBook.SequenceNumber, Is.EqualTo(42));

            var candles = Data(await shared.GetKlinesAsync(
                new GetKlinesRequest(symbol, SharedKlineInterval.OneHour, timestamp, timestamp.AddHours(1)),
                null,
                default));
            Assert.That(candles, Has.Length.EqualTo(1));
            Assert.That(candles[0].OpenTime, Is.EqualTo(timestamp));
            Assert.That(candles[0].ClosePrice, Is.EqualTo(50001m));
            Assert.That(candles[0].Volumes.QuantityInBaseAsset, Is.EqualTo(1.25m));

            var funding = await shared.GetFundingRateHistoryAsync(
                new GetFundingRateHistoryRequest(symbol, startTime: timestamp, endTime: timestamp.AddMinutes(90), limit: 1),
                null,
                default);
            Assert.That(Data(funding), Has.Length.EqualTo(1));
            Assert.That(funding.NextPageRequest?.EndTime, Is.EqualTo(timestamp.AddHours(1).AddMilliseconds(-1)));
            Assert.That(handler.Remaining, Is.Zero);
        }

        [Test]
        public async Task SharedGatewayTradingMapsOrdersFillsLeverageAndLedger()
        {
            using var handler = new GatewayHandler(
                new("public/auth", null, """{"access_token":"test-access","expires_in":900}"""),
                new(
                    "private/sell",
                    """{"instrument_name":"BTC_USDC-PERPETUAL","amount":0.001,"type":"limit","label":"shared-1","price":50000,"post_only":false,"reduce_only":true}""",
                    """{"order":{"order_id":"example-order","instrument_name":"BTC_USDC-PERPETUAL"},"trades":[{"post_only":false,"reduce_only":true}]}"""),
                new(
                    "private/get_user_trades_by_order",
                    """{"order_id":"example-order"}""",
                    """[{"instrument_name":"BTC_USDC-PERPETUAL","order_id":"example-order","trade_id":"trade-1","direction":"sell","price":50000,"amount":0.001,"fee":0.02,"fee_currency":"USDC","liquidity":"T","timestamp":1735689600000,"post_only":false,"reduce_only":true}]"""),
                new(
                    "private/get_leverage",
                    """{"instrument_name":"BTC_USDC-PERPETUAL","isolated":true}""",
                    """{"instrument_name":"BTC_USDC-PERPETUAL","leverage":null,"max_leverage":50}"""),
                new(
                    "private/set_leverage",
                    """{"instrument_name":"BTC_USDC-PERPETUAL","isolated":true,"leverage":5}""",
                    "null"),
                new(
                    "private/get_leverage",
                    """{"instrument_name":"BTC_USDC-PERPETUAL","isolated":true}""",
                    """{"instrument_name":"BTC_USDC-PERPETUAL","leverage":5,"max_leverage":50}"""),
                new(
                    "private/get_transaction_log",
                    """{"currency":"USDC","start_timestamp":1735689600000,"end_timestamp":1735693200000,"count":3}""",
                    """{"continuation":123,"logs":[{"id":124,"currency":"USDC","type":"trade","change":-0.02,"commission":null,"trade_id":"trade-1","timestamp":1735689600000}]}"""));

            using var httpClient = new HttpClient(handler);
            using var client = CreateClient(httpClient);
            var shared = client.GlobalDerivativesApi.SharedApi;
            var symbol = new SharedSymbol(TradingMode.PerpetualLinear, "BTC", "USDC");
            var timestamp = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc);

            var order = Data(await shared.PlaceFuturesOrderAsync(
                new PlaceFuturesOrderRequest(symbol, SharedOrderSide.Sell, SharedOrderType.Limit, SharedQuantity.Base(0.001m), 50000m, reduceOnly: true, clientOrderId: "shared-1"),
                default));
            Assert.That(order.Id, Is.EqualTo("example-order"));

            var fills = Data(await shared.GetFuturesOrderTradesAsync(new GetOrderTradesRequest(symbol, order.Id!), default));
            Assert.That(fills, Has.Length.EqualTo(1));
            Assert.That(fills[0].Side, Is.EqualTo(SharedOrderSide.Sell));
            Assert.That(fills[0].Role, Is.EqualTo(SharedRole.Taker));
            Assert.That(fills[0].FeeAsset, Is.EqualTo("USDC"));

            var leverage = Data(await shared.GetLeverageAsync(new GetLeverageRequest(symbol, marginMode: SharedMarginMode.Isolated), default));
            Assert.That(leverage.Leverage, Is.EqualTo(50m));
            var changed = Data(await shared.SetLeverageAsync(new SetLeverageRequest(symbol, 5m, marginMode: SharedMarginMode.Isolated), default));
            Assert.That(changed.Leverage, Is.EqualTo(5m));

            var ledger = await shared.GetLedgerAsync(new GetLedgerRequest("USDC", timestamp, timestamp.AddHours(1), limit: 3), null, default);
            var entries = Data(ledger);
            Assert.That(entries, Has.Length.EqualTo(1));
            Assert.That(entries[0].RelationId, Is.EqualTo("trade-1"));
            Assert.That(ledger.NextPageRequest?.Cursor, Is.EqualTo("123"));
            Assert.That(handler.Remaining, Is.Zero);
        }

        [Test]
        public void SharedApiResolvesBalancesAndPositionsByTradingMode()
        {
            var services = new ServiceCollection();
            services.AddCoinbase();
            using var provider = services.BuildServiceProvider();
            var shared = provider.GetRequiredService<ICoinbaseSharedApiClient>();

            Assert.That(shared.GetCapability<IGetBalancesRest>(TradingMode.PerpetualLinear)?.Capability, Is.SameAs(shared.GlobalDerivativesRest));
            Assert.That(shared.GetCapability<IGetPositionsRest>(TradingMode.PerpetualLinear)?.Capability, Is.SameAs(shared.GlobalDerivativesRest));
            Assert.That(shared.GetCapability<IGetBalancesRest>(TradingMode.Spot)?.Capability, Is.SameAs(shared.AdvancedTradeRest));
            Assert.That(shared.GetCapability<IGetPositionsRest>(TradingMode.DeliveryLinear)?.Capability, Is.SameAs(shared.AdvancedTradeRest));
        }

        [Test]
        public async Task ReplacingCredentialsExchangesANewAccessToken()
        {
            using var handler = new GatewayHandler(
                new("public/auth", null, """{"access_token":"test-access","expires_in":900}"""),
                new("private/get_positions", "{}", "[]"),
                new("public/auth", null, """{"access_token":"new-access","expires_in":900}"""),
                new("private/get_positions", "{}", "[]", AccessToken: "new-access"));

            using var httpClient = new HttpClient(handler);
            using var client = CreateClient(httpClient);
            Assert.That(Data(await client.GlobalDerivativesApi.Trading.GetPositionsAsync()), Is.Empty);

            using var newKey = ECDsa.Create(ECCurve.NamedCurves.nistP256);
            client.GlobalDerivativesApi.SetApiCredentials(new CoinbaseCredentials("new-test-key", newKey.ExportECPrivateKeyPem()));
            Assert.That(Data(await client.GlobalDerivativesApi.Trading.GetPositionsAsync()), Is.Empty);
            Assert.That(handler.Remaining, Is.Zero);
        }

        [Test]
        public async Task PrivateRequestsRequireCredentials()
        {
            using var handler = new GatewayHandler();
            using var httpClient = new HttpClient(handler);
            using var client = new CoinbaseRestClient(httpClient, null, Options.Create(new CoinbaseRestOptions()));
            var result = await client.GlobalDerivativesApi.Account.GetAccountSummariesAsync();

            Assert.That(result.Error, Is.TypeOf<NoApiCredentialsError>());
        }

        private static CoinbaseRestClient CreateClient(HttpClient httpClient)
        {
            using var key = ECDsa.Create(ECCurve.NamedCurves.nistP256);
            return new CoinbaseRestClient(httpClient, null, Options.Create(new CoinbaseRestOptions
            {
                ApiCredentials = new CoinbaseCredentials("test-key", key.ExportECPrivateKeyPem())
            }));
        }

        private static T Data<T>(HttpResult<T> result)
        {
            Assert.That(result.Success, Is.True, result.Error?.ToString());
            return result.Data!;
        }

        private sealed record Step(string Rpc, string? Parameters, string Payload, bool Error = false, string AccessToken = "test-access", HttpStatusCode StatusCode = HttpStatusCode.OK, string? Query = null);

        private sealed class GatewayHandler(params Step[] steps) : HttpMessageHandler
        {
            private readonly Queue<Step> _steps = new Queue<Step>(steps);

            public int Remaining => _steps.Count;

            protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
            {
                Assert.That(_steps, Is.Not.Empty, "Unexpected request");
                var step = _steps.Dequeue();
                if (step.Query != null)
                {
                    Assert.That(request.Method, Is.EqualTo(HttpMethod.Get));
                    Assert.That(request.RequestUri, Is.EqualTo(new Uri("https://drb.coinbase.com/api/v2/" + step.Rpc + step.Query)));
                    Assert.That(request.Content, Is.Null);
                    Assert.That(request.Headers.Authorization, Is.Null);
                    return CreateResponse(step, null);
                }

                Assert.That(request.Method, Is.EqualTo(HttpMethod.Post));
                Assert.That(request.RequestUri, Is.EqualTo(new Uri("https://drb.coinbase.com/api/v2/" + step.Rpc)));
                Assert.That(request.Content!.Headers.ContentType?.MediaType, Is.EqualTo("application/json"));

                using var body = JsonDocument.Parse(await request.Content.ReadAsStringAsync(cancellationToken));
                Assert.That(body.RootElement.GetProperty("jsonrpc").GetString(), Is.EqualTo("2.0"));
                Assert.That(body.RootElement.GetProperty("method").GetString(), Is.EqualTo(step.Rpc));
                var parameters = body.RootElement.GetProperty("params");
                if (step.Rpc == "public/auth")
                {
                    Assert.That(request.Headers.Authorization, Is.Null);
                    Assert.That(parameters.GetProperty("grant_type").GetString(), Is.EqualTo("coinbase_cdp"));
                    Assert.That(parameters.GetProperty("token").GetString()!.Split('.'), Has.Length.EqualTo(3));
                }
                else
                {
                    if (step.Rpc.StartsWith("public/", StringComparison.Ordinal))
                        Assert.That(request.Headers.Authorization, Is.Null);
                    else
                    {
                        Assert.That(request.Headers.Authorization?.Scheme, Is.EqualTo("Bearer"));
                        Assert.That(request.Headers.Authorization?.Parameter, Is.EqualTo(step.AccessToken));
                    }
                    using var expected = JsonDocument.Parse(step.Parameters!);
                    Assert.That(JsonElement.DeepEquals(parameters, expected.RootElement), Is.True, parameters.GetRawText());
                }

                return CreateResponse(step, body.RootElement.GetProperty("id").GetInt64());
            }

            private static HttpResponseMessage CreateResponse(Step step, long? id)
            {
                var field = step.Error ? "error" : "result";
                return new HttpResponseMessage(step.StatusCode)
                {
                    Content = new StringContent(
                        $"{{\"jsonrpc\":\"2.0\",\"id\":{id?.ToString() ?? "null"},\"{field}\":{step.Payload}}}",
                        Encoding.UTF8,
                        "application/json")
                };
            }
        }
    }
}
