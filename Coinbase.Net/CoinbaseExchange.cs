using CryptoExchange.Net.Objects;
using CryptoExchange.Net.RateLimiting.Filters;
using CryptoExchange.Net.RateLimiting.Guards;
using CryptoExchange.Net.RateLimiting.Interfaces;
using CryptoExchange.Net.RateLimiting;
using System;
using CryptoExchange.Net.SharedApis;
using CryptoExchange.Net;
using System.Text.Json.Serialization;
using Coinbase.Net.Converters;
using CryptoExchange.Net.Converters;

namespace Coinbase.Net
{
    /// <summary>
    /// Coinbase exchange information and configuration
    /// </summary>
    public static class CoinbaseExchange
    {
        /// <summary>
        /// Platform metadata
        /// </summary>
        public static PlatformInfo Metadata { get; } = new PlatformInfo(
                "Coinbase",
                "Coinbase",
                "https://raw.githubusercontent.com/JKorf/Coinbase.Net/master/Coinbase.Net/Icon/icon.png",
                "https://www.coinbase.com",
                ["https://docs.cdp.coinbase.com/api-reference/advanced-trade-api/rest-api/introduction",
                 "https://docs.cdp.coinbase.com/coinbase-app/introduction/welcome"],
                PlatformType.CryptoCurrencyExchange,
                CentralizationType.Centralized,
                CoinbaseEnvironment.All
                );

        /// <summary>
        /// Exchange name
        /// </summary>
        public static string ExchangeName => "Coinbase";

        /// <summary>
        /// Exchange name
        /// </summary>
        public static string DisplayName => "Coinbase";

        /// <summary>
        /// Url to exchange image
        /// </summary>
        public static string ImageUrl { get; } = "https://raw.githubusercontent.com/JKorf/Coinbase.Net/master/Coinbase.Net/Icon/icon.png";

        /// <summary>
        /// Url to the main website
        /// </summary>
        public static string Url { get; } = "https://www.coinbase.com";

        /// <summary>
        /// Urls to the API documentation
        /// </summary>
        public static string[] ApiDocsUrl { get; } = new[] {
            "https://docs.cdp.coinbase.com/api-reference/advanced-trade-api/rest-api/introduction",
            "https://docs.cdp.coinbase.com/coinbase-app/introduction/welcome"
            };

        /// <summary>
        /// Type of exchange
        /// </summary>
        public static ExchangeType Type { get; } = ExchangeType.CEX;

        internal static JsonSerializerContext _serializerContext = JsonSerializerContextCache.GetOrCreate<CoinbaseSourceGenerationContext>();
        internal static ParameterSerializationSettings _parameterSerializationSettings = new ParameterSerializationSettings
        {
            Decimal = DecimalSerialization.String,
            DateTimes = DateTimeSerialization.Rfc3339String,
            Array = ArrayParametersSerialization.MultipleValues
        };

        /// <summary>
        /// Aliases for Coinbase assets
        /// </summary>
        public static AssetAliasConfiguration AssetAliases { get; } = new AssetAliasConfiguration
        {
            Aliases = [
                new AssetAlias("USDC", SharedSymbol.UsdOrStable.ToUpperInvariant(), AliasType.OnlyToExchange)
            ]
        };

        /// <summary>
        /// Format a base and quote asset to a Coinbase recognized symbol 
        /// </summary>
        /// <param name="baseAsset">Base asset</param>
        /// <param name="quoteAsset">Quote asset</param>
        /// <param name="tradingMode">Trading mode</param>
        /// <param name="deliverTime">Delivery time for delivery futures</param>
        /// <returns></returns>
        public static string FormatSymbol(string baseAsset, string quoteAsset, TradingMode tradingMode, DateTime? deliverTime = null)
        {
            baseAsset = AssetAliases.CommonToExchangeName(baseAsset.ToUpperInvariant());
            quoteAsset = AssetAliases.CommonToExchangeName(quoteAsset.ToUpperInvariant());

            if (tradingMode == TradingMode.Spot)
                return $"{baseAsset}-{quoteAsset}";

            if (tradingMode.IsPerpetual())
                return $"{baseAsset}_{quoteAsset}-PERPETUAL";

            if (deliverTime == null)
                throw new ArgumentException("DeliverDate required for delivery futures symbol");

            return $"{baseAsset}-{deliverTime.Value:dd}{deliverTime.Value.ToString("MMM").ToUpper()}{deliverTime.Value:yy}-CDE";
        }

        /// <summary>
        /// Rate limiter configuration for the Coinbase API
        /// </summary>
        public static CoinbaseRateLimiters RateLimiter { get; set; } = new CoinbaseRateLimiters();
    }

    /// <summary>
    /// Rate limiter configuration for the Coinbase API
    /// </summary>
    public class CoinbaseRateLimiters
    {
        /// <summary>
        /// Event for when a rate limit is triggered
        /// </summary>
        public event Action<RateLimitEvent> RateLimitTriggered;

        /// <summary>
        /// Event when the rate limit is updated. Note that it's only updated when a request is send, so there are no specific updates when the current usage is decaying.
        /// </summary>
        public event Action<RateLimitUpdateEvent> RateLimitUpdated;

#pragma warning disable CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider declaring as nullable.
        /// <summary>
        /// ctor
        /// </summary>
        public CoinbaseRateLimiters()
#pragma warning restore CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider declaring as nullable.
        {
            Initialize();
        }

        /// <summary>
        /// Initialize the rate limits
        /// </summary>
        protected virtual void Initialize()
        {
            CoinbaseRestPublic = new RateLimitGate("Coinbase Public")
                .AddGuard(new RateLimitGuard(RateLimitGuard.PerHost, Array.Empty<IGuardFilter>(), 10, TimeSpan.FromSeconds(1), RateLimitWindowType.Sliding));
            CoinbaseRestPrivate = new RateLimitGate("Coinbase Private")
                .AddGuard(new RateLimitGuard(RateLimitGuard.PerApiKey, Array.Empty<IGuardFilter>(), 30, TimeSpan.FromSeconds(1), RateLimitWindowType.Sliding));
            GlobalDerivativesTickerAndBook = new RateLimitGate("Coinbase Global Derivatives Ticker and Order Book")
                .AddGuard(new RateLimitGuard(RateLimitGuard.PerHost, Array.Empty<IGuardFilter>(), 1, TimeSpan.FromSeconds(1), RateLimitWindowType.Sliding));
            CoinbaseSocket = new RateLimitGate("Coinbase Socket")
                .AddGuard(new RateLimitGuard(RateLimitGuard.PerHost, new LimitItemTypeFilter(RateLimitItemType.Connection), 750, TimeSpan.FromSeconds(1), RateLimitWindowType.Sliding))
                .AddGuard(new RateLimitGuard(RateLimitGuard.PerHost, new LimitItemTypeFilter(RateLimitItemType.Request), 8, TimeSpan.FromSeconds(1), RateLimitWindowType.Sliding));
            CoinbaseRestPublic.RateLimitTriggered += (x) => RateLimitTriggered?.Invoke(x);
            CoinbaseRestPublic.RateLimitUpdated += (x) => RateLimitUpdated?.Invoke(x);
            CoinbaseRestPrivate.RateLimitTriggered += (x) => RateLimitTriggered?.Invoke(x);
            CoinbaseRestPrivate.RateLimitUpdated += (x) => RateLimitUpdated?.Invoke(x);
            CoinbaseSocket.RateLimitTriggered += (x) => RateLimitTriggered?.Invoke(x);
            CoinbaseSocket.RateLimitUpdated += (x) => RateLimitUpdated?.Invoke(x);			
            GlobalDerivativesTickerAndBook.RateLimitTriggered += (x) => RateLimitTriggered?.Invoke(x);
            GlobalDerivativesTickerAndBook.RateLimitUpdated += (x) => RateLimitUpdated?.Invoke(x);
        }


        internal IRateLimitGate CoinbaseRestPublic { get; private set; }
        internal IRateLimitGate CoinbaseRestPrivate { get; private set; }
        internal IRateLimitGate GlobalDerivativesTickerAndBook { get; private set; }
        internal IRateLimitGate CoinbaseSocket { get; private set; }

    }
}
