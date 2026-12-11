namespace Coinbase.Net.Objects
{
    /// <summary>
    /// Api addresses
    /// </summary>
    public class CoinbaseApiAddresses
    {
        /// <summary>
        /// The address used by the CoinbaseRestClient for the API
        /// </summary>
        public string RestClientAddress { get; set; } = "";
        /// <summary>
        /// The address used by the CoinbaseRestClient for the Exchange API
        /// </summary>
        public string ExchangeRestClientAddress { get; set; } = "";
        /// <summary>
        /// The base address for the Global Derivatives REST API
        /// </summary>
        public string GlobalDerivativesRestClientAddress { get; set; } = "";
        /// <summary>
        /// The address used by the CoinbaseSocketClient for public data from the websocket Advanced Trade API
        /// </summary>
        public string SocketClientPublicAddress { get; set; } = "";
        /// <summary>
        /// The address used by the CoinbaseSocketClient for public data from the websocket Exchange API
        /// </summary>
        public string SocketExchangeApiPublicAddress { get; set; } = "";
        /// <summary>
        /// The address used by the CoinbaseSocketClient for user data from the websocket Advanced Trade API
        /// </summary>
        public string SocketClientPrivateAddress { get; set; } = "";

        /// <summary>
        /// Global Derivatives public WebSocket base address
        /// </summary>
        public string GlobalDerivativesSocketPublicAddress { get; set; } = "";

        /// <summary>
        /// Global Derivatives private WebSocket base address
        /// </summary>
        public string GlobalDerivativesSocketPrivateAddress { get; set; } = "";

        /// <summary>
        /// The default addresses to connect to the Coinbase API
        /// </summary>
        public static CoinbaseApiAddresses Default = new CoinbaseApiAddresses
        {
            RestClientAddress = "https://api.coinbase.com",
            ExchangeRestClientAddress = "https://api.exchange.coinbase.com",
            GlobalDerivativesRestClientAddress = "https://drb.coinbase.com",
            GlobalDerivativesSocketPublicAddress = "wss://streams.drb.coinbase.com",
            GlobalDerivativesSocketPrivateAddress = "wss://drb.coinbase.com",
            SocketClientPublicAddress = "wss://advanced-trade-ws.coinbase.com",
            SocketExchangeApiPublicAddress = "wss://ws-feed.exchange.coinbase.com",
            SocketClientPrivateAddress = "wss://advanced-trade-ws-user.coinbase.com"
        };
    }
}
