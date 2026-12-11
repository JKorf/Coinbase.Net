// 06-global-derivatives.cs
//
// Demonstrates: Global Derivatives instrument discovery, a native REST ticker,
// a Shared WebSocket order book snapshot, and public and private subscriptions.
//
// Setup: dotnet add package JKorf.Coinbase.Net

using Coinbase.Net;
using Coinbase.Net.Clients;
using Coinbase.Net.Enums;
using CryptoExchange.Net.SharedApis;

using var restClient = new CoinbaseRestClient();
using var socketClient = new CoinbaseSocketClient();

// Gateway instruments use names such as BTC_USDC-PERPETUAL.
var instruments = await restClient.GlobalDerivativesApi.ExchangeData.GetSymbolsAsync(
    "USDC",
    CoinbaseDerivativesSymbolKind.Future);

if (!instruments.Success)
{
    Console.WriteLine($"Instrument request failed: {instruments.Error}");
    return;
}

var instrument = instruments.Data.FirstOrDefault(x => x.Symbol == "BTC_USDC-PERPETUAL" && x.IsActive == true);
if (instrument is null)
{
    Console.WriteLine("BTC_USDC-PERPETUAL is unavailable in the current instrument list.");
    return;
}

var ticker = await restClient.GlobalDerivativesApi.ExchangeData.GetTickerAsync(instrument.Symbol);
if (ticker.Success)
    Console.WriteLine($"{ticker.Data.Symbol}: last={ticker.Data.LastPrice}, mark={ticker.Data.MarkPrice}");
else
    Console.WriteLine($"Ticker request failed: {ticker.Error}");

// Choose the gateway Shared API explicitly when an exchange exposes multiple surfaces.
var sharedSymbol = new SharedSymbol(TradingMode.PerpetualLinear, instrument.BaseAsset, instrument.QuoteAsset, instrument.Symbol);
IGetOrderBookSocket books = socketClient.GlobalDerivativesApi.SharedApi;
var book = await books.GetOrderBookAsync(new GetOrderBookRequest(sharedSymbol, limit: 10), default);
if (book.Success)
    Console.WriteLine($"Book snapshot: bids={book.Data.Bids.Length}, asks={book.Data.Asks.Length}");
else
    Console.WriteLine($"Book snapshot failed: {book.Error}");

var publicSubscription = await socketClient.GlobalDerivativesApi.ExchangeData.SubscribeToTickerUpdatesAsync(
    instrument.Symbol,
    update => Console.WriteLine($"{update.Data.Symbol} update: last={update.Data.LastPrice}"));
if (!publicSubscription.Success)
    Console.WriteLine($"Ticker subscription failed: {publicSubscription.Error}");

try
{
    var keyName = Environment.GetEnvironmentVariable("COINBASE_API_KEY_NAME");
    var privateKey = Environment.GetEnvironmentVariable("COINBASE_API_PRIVATE_KEY")?.Replace("\\n", "\n");
    if (!string.IsNullOrWhiteSpace(keyName) && !string.IsNullOrWhiteSpace(privateKey))
    {
        // The gateway authenticates private requests and streams using CDP credentials.
        restClient.GlobalDerivativesApi.SetApiCredentials(new CoinbaseCredentials(keyName, privateKey));
        socketClient.GlobalDerivativesApi.SetApiCredentials(new CoinbaseCredentials(keyName, privateKey));

        var account = await restClient.GlobalDerivativesApi.Account.GetAccountSummaryAsync(instrument.QuoteAsset);
        if (account.Success)
            Console.WriteLine($"{account.Data.Asset}: balance={account.Data.Balance}, available={account.Data.AvailableFunds}");
        else
            Console.WriteLine($"Account summary failed: {account.Error}");

        var userSubscription = await socketClient.GlobalDerivativesApi.Trading.SubscribeToUserChangesUpdatesAsync(
            instrument.Symbol,
            update => Console.WriteLine($"Orders={update.Data.Orders.Length}, fills={update.Data.Trades.Length}, positions={update.Data.Positions.Length}"));
        if (!userSubscription.Success)
            Console.WriteLine($"User changes subscription failed: {userSubscription.Error}");
    }
    else
    {
        Console.WriteLine("Set COINBASE_API_KEY_NAME and COINBASE_API_PRIVATE_KEY to enable private reads and streams.");
    }

    await Task.Delay(TimeSpan.FromSeconds(10));
}
finally
{
    await socketClient.UnsubscribeAllAsync();
}
