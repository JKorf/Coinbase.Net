using Coinbase.Net.Clients;
using Coinbase.Net.Interfaces.Clients;
using Coinbase.Net.Objects.Models;
using CryptoExchange.Net.Authentication;
using CryptoExchange.Net.Clients;
using CryptoExchange.Net.Objects;
using CryptoExchange.Net.Objects.Sockets;
using CryptoExchange.Net.SharedApis;
using CryptoExchange.Net.Sockets.Default;
using CryptoExchange.Net.Sockets.Default.Interfaces;
using CryptoExchange.Net.Sockets.HighPerf.Interfaces;
using CryptoExchange.Net.Testing.Implementations;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.IO.Pipelines;
using System.Security.Cryptography;
using System.Text.Json;
using System.Threading.Tasks;

namespace Coinbase.Net.UnitTests
{
    [TestFixture]
    public class GlobalDerivativesSocketTests
    {
        private const string _symbol = "BTC_USDC-PERPETUAL";
        private const string _publicAddress = "wss://streams.drb.coinbase.com/ws/api/v2";
        private const string _privateAddress = "wss://drb.coinbase.com/ws/api/v2";

        [Test]
        public async Task PublicStreamsShareConnectionAndRouteByChannel()
        {
            using var client = new CoinbaseSocketClient();
            var api = client.GlobalDerivativesApi;
            var factory = new GatewaySocketFactory();
            ((SocketApiClient)api).SocketFactory = factory;
            var requests = new List<string>();
            factory.Socket.OnMessageSend += json =>
            {
                using var document = JsonDocument.Parse(json);
                var request = document.RootElement;
                var method = request.GetProperty("method").GetString()!;
                var channels = request.GetProperty("params").GetProperty("channels");
                requests.Add(method + ":" + channels[0].GetString());
                Reply(factory.Socket, request, channels.GetRawText());
            };

            var ticker = new TaskCompletionSource<DataEvent<CoinbaseDerivativesTicker>>(TaskCreationOptions.RunContinuationsAsynchronously);
            var book = new TaskCompletionSource<DataEvent<SharedIncrementalOrderBook>>(TaskCreationOptions.RunContinuationsAsynchronously);
            var tickerSubscription = await api.ExchangeData.SubscribeToTickerUpdatesAsync(_symbol, data => ticker.TrySetResult(data));
            var bookSubscription = await api.SharedApi.SubscribeToIncrementalOrderBookUpdatesAsync(
                new SubscribeOrderBookRequest(new SharedSymbol(TradingMode.PerpetualLinear, "BTC", "USDC")),
                data => book.TrySetResult(data),
                default);

            Assert.That(tickerSubscription.Success, Is.True, tickerSubscription.Error?.ToString());
            Assert.That(bookSubscription.Success, Is.True, bookSubscription.Error?.ToString());
            Assert.That(factory.Addresses, Is.EqualTo(new[] { _publicAddress }));
            Assert.That(tickerSubscription.Data.SocketId, Is.EqualTo(bookSubscription.Data.SocketId));
            Assert.That(requests, Is.EqualTo(new[] { "public/subscribe:ticker.BTC_USDC-PERPETUAL.100ms", "public/subscribe:book.BTC_USDC-PERPETUAL.100ms" }));

            factory.Socket.InvokeMessage("""{"jsonrpc":"2.0","method":"subscription","params":{"channel":"ticker.BTC_USDC-PERPETUAL.100ms","data":{"instrument_name":"BTC_USDC-PERPETUAL","last_price":50000,"timestamp":1735689600000}}}""");
            factory.Socket.InvokeMessage("""{"jsonrpc":"2.0","method":"subscription","params":{"channel":"book.BTC_USDC-PERPETUAL.100ms","data":{"type":"change","instrument_name":"BTC_USDC-PERPETUAL","prev_change_id":40,"change_id":42,"timestamp":1735689600000,"asks":[["delete",50000,1]],"bids":[["new",49995,2]]}}}""");

            Assert.That((await ticker.Task.WaitAsync(TimeSpan.FromSeconds(2))).Data.LastPrice, Is.EqualTo(50000m));
            var bookUpdate = await book.Task.WaitAsync(TimeSpan.FromSeconds(2));
            Assert.That(bookUpdate.Data.SequenceNumber, Is.EqualTo(42));
            Assert.That(bookUpdate.Data.Asks[0].Quantity, Is.Zero);

            await tickerSubscription.Data.CloseAsync();
            Assert.That(requests[^1], Is.EqualTo("public/unsubscribe:ticker.BTC_USDC-PERPETUAL.100ms"));
        }

        [Test]
        public async Task PrivateSubscriptionsAuthenticateAndShareChangesStream()
        {
            using var key = ECDsa.Create(ECCurve.NamedCurves.nistP256);
            using var client = new CoinbaseSocketClient(options =>
                options.ApiCredentials = new CoinbaseCredentials("test-key", key.ExportECPrivateKeyPem()));
            var api = client.GlobalDerivativesApi;
            var factory = new GatewaySocketFactory();
            ((SocketApiClient)api).SocketFactory = factory;
            var methods = new List<string>();
            factory.Socket.OnMessageSend += json =>
            {
                using var document = JsonDocument.Parse(json);
                var request = document.RootElement;
                var method = request.GetProperty("method").GetString()!;
                methods.Add(method);
                var parameters = request.GetProperty("params");
                if (method == "public/auth")
                {
                    Assert.That(parameters.GetProperty("grant_type").GetString(), Is.EqualTo("coinbase_cdp"));
                    Assert.That(parameters.GetProperty("token").GetString()!.Split('.'), Has.Length.EqualTo(3));
                    Reply(factory.Socket, request, """{"access_token":"test-access","expires_in":900}""");
                }
                else
                {
                    var channels = parameters.GetProperty("channels");
                    Assert.That(channels[0].GetString(), Is.AnyOf("user.changes.future.any.100ms", "user.isolated.portfolio.USDC"));
                    Reply(factory.Socket, request, channels.GetRawText());
                }
            };

            var orders = new List<SharedFuturesOrderUpdate>();
            var positions = new List<SharedPosition>();
            var portfolio = new TaskCompletionSource<CoinbaseDerivativesPortfolioUpdate>(TaskCreationOptions.RunContinuationsAsynchronously);
            var orderSubscription = await api.SharedApi.SubscribeToFuturesOrderUpdatesAsync(
                new SubscribeFuturesOrderRequest(TradingMode.PerpetualLinear),
                data => orders.AddRange(data.Data),
                default);
            var positionSubscription = await api.SharedApi.SubscribeToPositionUpdatesAsync(
                new SubscribePositionRequest(TradingMode.PerpetualLinear),
                data => positions.AddRange(data.Data),
                default);

            var portfolioSubscription = await api.Account.SubscribeToIsolatedPortfolioUpdatesAsync("USDC", data => portfolio.TrySetResult(data.Data));

            Assert.That(portfolioSubscription.Success, Is.True, portfolioSubscription.Error?.ToString());
            Assert.That(orderSubscription.Success, Is.True, orderSubscription.Error?.ToString());
            Assert.That(positionSubscription.Success, Is.True, positionSubscription.Error?.ToString());
            Assert.That(factory.Addresses, Is.EqualTo(new[] { _privateAddress }));
            Assert.That(methods[0], Is.EqualTo("public/auth"));
            Assert.That(methods.FindAll(x => x == "public/auth"), Has.Count.EqualTo(1));
            Assert.That(methods.FindAll(x => x == "private/subscribe"), Is.Not.Empty);

            const string changes = """{"jsonrpc":"2.0","method":"subscription","params":{"channel":"user.changes.future.any.100ms","data":{"orders":[{"order_id":"example-order","instrument_name":"BTC_USDC-PERPETUAL","direction":"buy","order_type":"limit","order_state":"open"}],"positions":[{"instrument_name":"BTC_USDC-PERPETUAL","direction":"buy","size":0.002}],"trades":[]}}}""";
            factory.Socket.InvokeMessage(changes);
            Assert.That(orders[0].OrderId, Is.EqualTo("example-order"));
            Assert.That(positions[0].PositionSide, Is.EqualTo(SharedPositionSide.Long));

            factory.Socket.InvokeMessage("""{"jsonrpc":"2.0","method":"subscription","params":{"channel":"user.isolated.portfolio.USDC","data":{"available_funds":40,"currency":"USDC","equity":50,"main_uid":1000,"user_id":123456}}}""");
            var portfolioUpdate = await portfolio.Task.WaitAsync(TimeSpan.FromSeconds(2));
            Assert.That(portfolioUpdate.UserId, Is.EqualTo(123456));
            Assert.That(portfolioUpdate.AvailableFunds, Is.EqualTo(40m));

            await orderSubscription.Data.CloseAsync();
            Assert.That(methods, Does.Not.Contain("private/unsubscribe"));
            factory.Socket.InvokeMessage(changes);
            Assert.That(positions, Has.Count.EqualTo(2));
            Assert.That(orders, Has.Count.EqualTo(1));
        }

        [Test]
        public async Task PrivateSubscriptionsRequireCredentialsAndDiscoveryExposesGateway()
        {
            using var provider = new ServiceCollection().AddCoinbase().BuildServiceProvider();
            var client = provider.GetRequiredService<ICoinbaseSocketClient>();
            var shared = provider.GetRequiredService<ICoinbaseSharedApiClient>();

            Assert.That(shared.GlobalDerivativesSocket, Is.SameAs(client.GlobalDerivativesApi.SharedApi));
            var result = await client.GlobalDerivativesApi.Account.SubscribeToPortfolioUpdatesAsync("USDC", _ => Assert.Fail());
            Assert.That(result.Error, Is.TypeOf<NoApiCredentialsError>());
        }

        [Test]
        public async Task SharedOrderBookSnapshotUsesTheRpcSocket()
        {
            using var client = new CoinbaseSocketClient();
            var api = client.GlobalDerivativesApi;
            var factory = new GatewaySocketFactory();
            ((SocketApiClient)api).SocketFactory = factory;
            factory.Socket.OnMessageSend += json =>
            {
                using var document = JsonDocument.Parse(json);
                var request = document.RootElement;
                Assert.That(request.GetProperty("method").GetString(), Is.EqualTo("public/get_order_book"));
                using var expected = JsonDocument.Parse("""{"instrument_name":"BTC_USDC-PERPETUAL","depth":5}""");
                Assert.That(JsonElement.DeepEquals(request.GetProperty("params"), expected.RootElement), Is.True);
                Reply(factory.Socket, request, """{"instrument_name":"BTC_USDC-PERPETUAL","change_id":42,"asks":[[50001,0.2]],"bids":[[50000,0.1]]}""");
            };

            var symbol = new SharedSymbol(TradingMode.PerpetualLinear, "BTC", "USDC");
            var snapshot = await api.SharedApi.GetOrderBookAsync(new GetOrderBookRequest(symbol, 5), default);

            Assert.That(snapshot.Success, Is.True, snapshot.Error?.ToString());
            Assert.That(snapshot.Data.SequenceNumber, Is.EqualTo(42));
            Assert.That(snapshot.Data.Bids[0].Quantity, Is.EqualTo(0.1m));
            Assert.That(factory.Addresses, Is.EqualTo(new[] { _privateAddress }));
        }

        [Test]
        public async Task SharedFuturesOrderRequestsAuthenticateAndUseTheGateway()
        {
            using var key = ECDsa.Create(ECCurve.NamedCurves.nistP256);
            using var client = new CoinbaseSocketClient(options =>
                options.ApiCredentials = new CoinbaseCredentials("test-key", key.ExportECPrivateKeyPem()));
            var api = client.GlobalDerivativesApi;
            var factory = new GatewaySocketFactory();
            ((SocketApiClient)api).SocketFactory = factory;
            var expected = new Queue<(string Method, string Parameters, string Result)>([
                ("private/buy", """{"instrument_name":"BTC_USDC-PERPETUAL","amount":0.001,"type":"limit","label":"shared-1","price":50000,"post_only":true,"reject_post_only":true}""", """{"order":{"order_id":"order-1"}}"""),
                ("private/get_order_state_by_label", """{"currency":"USDC","label":"shared-1"}""", """[{"instrument_name":"BTC_USDC-PERPETUAL","order_id":"order-1","label":"shared-1","amount":0.001}]"""),
                ("private/edit", """{"order_id":"order-1","amount":0.001,"price":50100}""", """{"order":{"order_id":"order-1"}}"""),
                ("private/get_order_state_by_label", """{"currency":"USDC","label":"shared-1"}""", """[{"instrument_name":"BTC_USDC-PERPETUAL","order_id":"order-1","label":"shared-1"}]"""),
                ("private/cancel", """{"order_id":"order-1"}""", """{"order_id":"order-1","order_state":"cancelled"}"""),
                ("private/get_open_orders", """{"kind":"future"}""", """[{"instrument_name":"BTC_USDC-PERPETUAL","order_id":"order-2"},{"instrument_name":"BTC-PERPETUAL","order_id":"unrelated"}]"""),
                ("private/cancel_all_by_instrument", """{"instrument_name":"BTC_USDC-PERPETUAL"}""", "1")
            ]);
            var authentications = 0;
            factory.Socket.OnMessageSend += json =>
            {
                using var requestDocument = JsonDocument.Parse(json);
                var request = requestDocument.RootElement;
                var method = request.GetProperty("method").GetString();
                if (method == "public/auth")
                {
                    authentications++;
                    Reply(factory.Socket, request, """{"access_token":"test-access","expires_in":900}""");
                    return;
                }

                Assert.That(authentications, Is.EqualTo(1));
                var step = expected.Dequeue();
                Assert.That(method, Is.EqualTo(step.Method));
                using var parameters = JsonDocument.Parse(step.Parameters);
                Assert.That(JsonElement.DeepEquals(request.GetProperty("params"), parameters.RootElement), Is.True, json);
                Reply(factory.Socket, request, step.Result);
            };

            var symbol = new SharedSymbol(TradingMode.PerpetualLinear, "BTC", "USDC");
            var placed = await api.SharedApi.PlaceFuturesOrderAsync(
                new PlaceFuturesOrderRequest(symbol, SharedOrderSide.Buy, SharedOrderType.LimitMaker, SharedQuantity.Base(0.001m), 50000m, clientOrderId: "shared-1"),
                default);
            Assert.That(placed.Success, Is.True, placed.Error?.ToString());
            Assert.That(placed.Data.Id, Is.EqualTo("order-1"));

            var edited = await api.SharedApi.EditFuturesOrderByClientOrderIdAsync(new EditOrderRequest(symbol, "shared-1", price: 50100m), default);
            Assert.That(edited.Success, Is.True, edited.Error?.ToString());
            Assert.That(edited.Data.Id, Is.EqualTo("order-1"));

            var canceled = await api.SharedApi.CancelFuturesOrderByClientOrderIdAsync(new CancelOrderRequest(symbol, "shared-1"), default);
            Assert.That(canceled.Success, Is.True, canceled.Error?.ToString());
            Assert.That(canceled.Data.Id, Is.EqualTo("order-1"));

            var canceledAll = await api.SharedApi.CancelAllFuturesOrdersAsync(new CancelAllOrdersRequest(), default);
            Assert.That(canceledAll.Success, Is.True, canceledAll.Error?.ToString());
            Assert.That(expected, Is.Empty);
            Assert.That(factory.Addresses, Is.EqualTo(new[] { _privateAddress }));
        }

        private static void Reply(TestSocket socket, JsonElement request, string result)
            => socket.InvokeMessage($"{{\"jsonrpc\":\"2.0\",\"id\":{request.GetProperty("id").GetInt32()},\"result\":{result}}}");

        private sealed class GatewaySocketFactory : IWebsocketFactory
        {
            public TestSocket Socket { get; } = new TestSocket(_publicAddress);
            public List<string> Addresses { get; } = [];

            public IWebsocket CreateWebsocket(ILogger logger, SocketConnection connection, WebSocketParameters parameters)
            {
                Addresses.Add(parameters.Uri.AbsoluteUri);
                Socket.Connection = connection;
                Socket.Uri = parameters.Uri;
                return Socket;
            }

            public IHighPerfWebsocket CreateHighPerfWebsocket(ILogger logger, WebSocketParameters parameters, PipeWriter pipeWriter) => throw new NotSupportedException();
        }
    }
}
