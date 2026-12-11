using CryptoExchange.Net.Authentication;
using CryptoExchange.Net.Objects.Options;

namespace Coinbase.Net.Objects.Options
{
    /// <summary>
    /// Options for the CoinbaseRestClient
    /// </summary>
    public class CoinbaseRestOptions : RestExchangeOptions<CoinbaseEnvironment, CoinbaseCredentials>
    {
        /// <summary>
        /// Default options for new clients
        /// </summary>
        internal static CoinbaseRestOptions Default { get; set; } = new CoinbaseRestOptions()
        {
            Environment = CoinbaseEnvironment.Live,
            AutoTimestamp = true
        };

        /// <summary>
        /// ctor
        /// </summary>
        public CoinbaseRestOptions()
        {
            Default?.Set(this);
        }

        /// <summary>
        /// Advanced Trade API options
        /// </summary>
        public RestApiOptions AdvancedTradeOptions { get; private set; } = new RestApiOptions();

        /// <summary>
        /// Exchange API options
        /// </summary>
        public RestApiOptions ExchangeOptions { get; private set; } = new RestApiOptions();

        /// <summary>
        /// Global Derivatives API options
        /// </summary>
        public RestApiOptions GlobalDerivativesOptions { get; private set; } = new RestApiOptions();

        internal CoinbaseRestOptions Set(CoinbaseRestOptions targetOptions)
        {
            targetOptions = base.Set<CoinbaseRestOptions>(targetOptions);
            targetOptions.AdvancedTradeOptions = AdvancedTradeOptions.Set(targetOptions.AdvancedTradeOptions);
            targetOptions.ExchangeOptions = ExchangeOptions.Set(targetOptions.ExchangeOptions);
            targetOptions.GlobalDerivativesOptions = GlobalDerivativesOptions.Set(targetOptions.GlobalDerivativesOptions);
            return targetOptions;
        }
    }
}
