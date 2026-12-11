using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Coinbase.Net.Objects.Models
{
    /// <summary>
    /// Global Derivatives portfolio simulation
    /// </summary>
    public record CoinbaseDerivativesPortfolioSimulation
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
        /// ["<c>available_subaccount_transfer_funds</c>"] Available Subaccount Transfer Funds
        /// </summary>
        [JsonPropertyName("available_subaccount_transfer_funds")]
        public decimal? AvailableSubaccountTransferFunds { get; set; }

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
        /// ["<c>cross_collateral_enabled</c>"] Cross Collateral Enabled
        /// </summary>
        [JsonPropertyName("cross_collateral_enabled")]
        public bool? CrossCollateralEnabled { get; set; }

        /// <summary>
        /// ["<c>currency</c>"] Asset
        /// </summary>
        [JsonPropertyName("currency")]
        public string? Asset { get; set; }

        /// <summary>
        /// ["<c>delta_total</c>"] Delta Total
        /// </summary>
        [JsonPropertyName("delta_total")]
        public decimal? DeltaTotal { get; set; }

        /// <summary>
        /// ["<c>delta_total_map</c>"] Delta Total Map
        /// </summary>
        [JsonPropertyName("delta_total_map")]
        public Dictionary<string, decimal>? DeltaTotalMap { get; set; }

        /// <summary>
        /// ["<c>equity</c>"] Equity
        /// </summary>
        [JsonPropertyName("equity")]
        public decimal? Equity { get; set; }

        /// <summary>
        /// ["<c>fee_balance</c>"] Fee Balance
        /// </summary>
        [JsonPropertyName("fee_balance")]
        public decimal? FeeBalance { get; set; }

        /// <summary>
        /// ["<c>futures_pl</c>"] Futures Pl
        /// </summary>
        [JsonPropertyName("futures_pl")]
        public decimal? FuturesPl { get; set; }

        /// <summary>
        /// ["<c>futures_session_rpl</c>"] Futures Session Rpl
        /// </summary>
        [JsonPropertyName("futures_session_rpl")]
        public decimal? FuturesSessionRpl { get; set; }

        /// <summary>
        /// ["<c>futures_session_upl</c>"] Futures Session Upl
        /// </summary>
        [JsonPropertyName("futures_session_upl")]
        public decimal? FuturesSessionUpl { get; set; }

        /// <summary>
        /// ["<c>initial_margin</c>"] Initial Margin
        /// </summary>
        [JsonPropertyName("initial_margin")]
        public decimal? InitialMargin { get; set; }

        /// <summary>
        /// ["<c>locked_balance</c>"] Locked Balance
        /// </summary>
        [JsonPropertyName("locked_balance")]
        public decimal? LockedBalance { get; set; }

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
        /// ["<c>margin_model</c>"] Margin Model
        /// </summary>
        [JsonPropertyName("margin_model")]
        public string? MarginModel { get; set; }

        /// <summary>
        /// ["<c>options_delta</c>"] Options Delta
        /// </summary>
        [JsonPropertyName("options_delta")]
        public decimal? OptionsDelta { get; set; }

        /// <summary>
        /// ["<c>options_gamma</c>"] Options Gamma
        /// </summary>
        [JsonPropertyName("options_gamma")]
        public decimal? OptionsGamma { get; set; }

        /// <summary>
        /// ["<c>options_gamma_map</c>"] Options Gamma Map
        /// </summary>
        [JsonPropertyName("options_gamma_map")]
        public Dictionary<string, decimal>? OptionsGammaMap { get; set; }

        /// <summary>
        /// ["<c>options_pl</c>"] Options Pl
        /// </summary>
        [JsonPropertyName("options_pl")]
        public decimal? OptionsPl { get; set; }

        /// <summary>
        /// ["<c>options_session_rpl</c>"] Options Session Rpl
        /// </summary>
        [JsonPropertyName("options_session_rpl")]
        public decimal? OptionsSessionRpl { get; set; }

        /// <summary>
        /// ["<c>options_session_upl</c>"] Options Session Upl
        /// </summary>
        [JsonPropertyName("options_session_upl")]
        public decimal? OptionsSessionUpl { get; set; }

        /// <summary>
        /// ["<c>options_theta</c>"] Options Theta
        /// </summary>
        [JsonPropertyName("options_theta")]
        public decimal? OptionsTheta { get; set; }

        /// <summary>
        /// ["<c>options_theta_map</c>"] Options Theta Map
        /// </summary>
        [JsonPropertyName("options_theta_map")]
        public Dictionary<string, decimal>? OptionsThetaMap { get; set; }

        /// <summary>
        /// ["<c>options_value</c>"] Options Value
        /// </summary>
        [JsonPropertyName("options_value")]
        public decimal? OptionsValue { get; set; }

        /// <summary>
        /// ["<c>options_vega</c>"] Options Vega
        /// </summary>
        [JsonPropertyName("options_vega")]
        public decimal? OptionsVega { get; set; }

        /// <summary>
        /// ["<c>options_vega_map</c>"] Options Vega Map
        /// </summary>
        [JsonPropertyName("options_vega_map")]
        public Dictionary<string, decimal>? OptionsVegaMap { get; set; }

        /// <summary>
        /// ["<c>portfolio_margining_enabled</c>"] Portfolio Margining Enabled
        /// </summary>
        [JsonPropertyName("portfolio_margining_enabled")]
        public bool? PortfolioMarginingEnabled { get; set; }

        /// <summary>
        /// ["<c>projected_delta_total</c>"] Projected Delta Total
        /// </summary>
        [JsonPropertyName("projected_delta_total")]
        public decimal? ProjectedDeltaTotal { get; set; }

        /// <summary>
        /// ["<c>projected_initial_margin</c>"] Projected Initial Margin
        /// </summary>
        [JsonPropertyName("projected_initial_margin")]
        public decimal? ProjectedInitialMargin { get; set; }

        /// <summary>
        /// ["<c>projected_maintenance_margin</c>"] Projected Maintenance Margin
        /// </summary>
        [JsonPropertyName("projected_maintenance_margin")]
        public decimal? ProjectedMaintenanceMargin { get; set; }

        /// <summary>
        /// ["<c>session_rpl</c>"] Session Rpl
        /// </summary>
        [JsonPropertyName("session_rpl")]
        public decimal? SessionRpl { get; set; }

        /// <summary>
        /// ["<c>session_upl</c>"] Session Upl
        /// </summary>
        [JsonPropertyName("session_upl")]
        public decimal? SessionUpl { get; set; }

        /// <summary>
        /// ["<c>spot_reserve</c>"] Spot Reserve
        /// </summary>
        [JsonPropertyName("spot_reserve")]
        public decimal? SpotReserve { get; set; }

        /// <summary>
        /// ["<c>total_delta_total_usd</c>"] Total Delta Total Usd
        /// </summary>
        [JsonPropertyName("total_delta_total_usd")]
        public decimal? TotalDeltaTotalUsd { get; set; }

        /// <summary>
        /// ["<c>total_equity_usd</c>"] Total Equity Usd
        /// </summary>
        [JsonPropertyName("total_equity_usd")]
        public decimal? TotalEquityUsd { get; set; }

        /// <summary>
        /// ["<c>total_initial_margin_usd</c>"] Total Initial Margin Usd
        /// </summary>
        [JsonPropertyName("total_initial_margin_usd")]
        public decimal? TotalInitialMarginUsd { get; set; }

        /// <summary>
        /// ["<c>total_maintenance_margin_usd</c>"] Total Maintenance Margin Usd
        /// </summary>
        [JsonPropertyName("total_maintenance_margin_usd")]
        public decimal? TotalMaintenanceMarginUsd { get; set; }

        /// <summary>
        /// ["<c>total_margin_balance_usd</c>"] Total Margin Balance Usd
        /// </summary>
        [JsonPropertyName("total_margin_balance_usd")]
        public decimal? TotalMarginBalanceUsd { get; set; }

        /// <summary>
        /// ["<c>total_pl</c>"] Total Pl
        /// </summary>
        [JsonPropertyName("total_pl")]
        public decimal? TotalPl { get; set; }
    }
}
