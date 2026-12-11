using System.Text.Json.Serialization;

namespace Coinbase.Net.Objects.Models
{
    /// <summary>
    /// Global Derivatives currency portfolio
    /// </summary>
    public record CoinbaseDerivativesCurrencyPortfolio
    {
        /// <summary>
        /// ["<c>additional_reserve</c>"] Additional Reserve
        /// </summary>
        [JsonPropertyName("additional_reserve")]
        public decimal? AdditionalReserve { get; set; }

        /// <summary>
        /// ["<c>available_funds</c>"] Available Funds
        /// </summary>
        [JsonPropertyName("available_funds")]
        public decimal? AvailableFunds { get; set; }

        /// <summary>
        /// ["<c>available_withdrawal_funds</c>"] Available Withdrawal Funds
        /// </summary>
        [JsonPropertyName("available_withdrawal_funds")]
        public decimal? AvailableWithdrawalFunds { get; set; }

        /// <summary>
        /// ["<c>balance</c>"] Balance
        /// </summary>
        [JsonPropertyName("balance")]
        public decimal? Balance { get; set; }

        /// <summary>
        /// ["<c>currency</c>"] Asset
        /// </summary>
        [JsonPropertyName("currency")]
        public string Asset { get; set; } = string.Empty;

        /// <summary>
        /// ["<c>equity</c>"] Equity
        /// </summary>
        [JsonPropertyName("equity")]
        public decimal? Equity { get; set; }

        /// <summary>
        /// ["<c>initial_margin</c>"] Initial Margin
        /// </summary>
        [JsonPropertyName("initial_margin")]
        public decimal? InitialMargin { get; set; }

        /// <summary>
        /// ["<c>maintenance_margin</c>"] Maintenance Margin
        /// </summary>
        [JsonPropertyName("maintenance_margin")]
        public decimal? MaintenanceMargin { get; set; }

        /// <summary>
        /// ["<c>margin_balance</c>"] Margin Balance
        /// </summary>
        [JsonPropertyName("margin_balance")]
        public decimal? MarginBalance { get; set; }

        /// <summary>
        /// ["<c>spot_reserve</c>"] Spot Reserve
        /// </summary>
        [JsonPropertyName("spot_reserve")]
        public decimal? SpotReserve { get; set; }
    }
}
