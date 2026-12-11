using System;
using Coinbase.Net.Enums;
using Coinbase.Net.Objects.Models;
using CryptoExchange.Net.Objects;
using System.Threading;
using System.Threading.Tasks;

namespace Coinbase.Net.Interfaces.Clients.GlobalDerivativesApi
{
    /// <summary>
    /// Global Derivatives account endpoints
    /// </summary>
    public interface ICoinbaseRestClientGlobalDerivativesApiAccount
    {
        /// <summary>
        /// Get account balances and risk metrics for one asset
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.cdp.coinbase.com/api-reference/account-management/private-get_account_summary" /><br />
        /// Endpoint:<br />
        /// POST /api/v2/private/get_account_summary
        /// </para>
        /// </summary>
        /// <param name="asset">["<c>currency</c>"] Asset</param>
        /// <param name="subaccountId">["<c>subaccount_id</c>"] Subaccount identifier</param>
        /// <param name="extended">["<c>extended</c>"] Include extended account information</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<CoinbaseDerivativesAccountSummary>> GetAccountSummaryAsync(
            string asset,
            long? subaccountId = null,
            bool? extended = null,
            CancellationToken ct = default);

        /// <summary>
        /// Get account balances and risk metrics by asset
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.cdp.coinbase.com/api-reference/account-management/private-get_account_summaries" /><br />
        /// Endpoint:<br />
        /// POST /api/v2/private/get_account_summaries
        /// </para>
        /// </summary>
        /// <param name="subaccountId">["<c>subaccount_id</c>"] Subaccount identifier</param>
        /// <param name="extended">["<c>extended</c>"] Include extended account information</param>
        /// <param name="includeIsolated">["<c>include_isolated</c>"] Include isolated-margin subaccounts</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<CoinbaseDerivativesAccountSummaries>> GetAccountSummariesAsync(
            long? subaccountId = null,
            bool? extended = null,
            bool? includeIsolated = null,
            CancellationToken ct = default);

        /// <summary>
        /// Change or preview an account margin model
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.cdp.coinbase.com/api-reference/account-management/private-change_margin_model" /><br />
        /// Endpoint:<br />
        /// POST /api/v2/private/change_margin_model
        /// </para>
        /// </summary>
        /// <param name="marginModel">["<c>margin_model</c>"] Margin model to apply</param>
        /// <param name="userId">["<c>user_id</c>"] Account or subaccount identifier</param>
        /// <param name="dryRun">["<c>dry_run</c>"] Preview the change without applying it</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<CoinbaseDerivativesMarginChange[]>> ChangeMarginModelAsync(
            CoinbaseDerivativesMarginModel marginModel,
            long? userId = null,
            bool? dryRun = null,
            CancellationToken ct = default);

        /// <summary>
        /// Transfer funds between the main account and a subaccount or between subaccounts
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.cdp.coinbase.com/api-reference/wallet/private-submit_transfer_between_subaccounts" /><br />
        /// Endpoint:<br />
        /// POST /api/v2/private/submit_transfer_between_subaccounts
        /// </para>
        /// </summary>
        /// <param name="asset">["<c>currency</c>"] Asset</param>
        /// <param name="quantity">["<c>amount</c>"] Quantity to transfer</param>
        /// <param name="destinationId">["<c>destination</c>"] Destination subaccount identifier</param>
        /// <param name="sourceId">["<c>source</c>"] Source account identifier. Defaults to the current account.</param>
        /// <param name="nonce">["<c>nonce</c>"] Idempotency nonce</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<CoinbaseDerivativesTransfer>> TransferBetweenSubaccountsAsync(
            string asset,
            decimal quantity,
            long destinationId,
            long? sourceId = null,
            string? nonce = null,
            CancellationToken ct = default);

        /// <summary>
        /// Get the account-wide cancel-on-disconnect setting
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.cdp.coinbase.com/api-reference/session-management/private-get_cancel_on_disconnect" /><br />
        /// Endpoint:<br />
        /// POST /api/v2/private/get_cancel_on_disconnect
        /// </para>
        /// </summary>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<bool>> GetCancelOnDisconnectAsync(CancellationToken ct = default);

        /// <summary>
        /// Get Access Log
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.cdp.coinbase.com/api-reference/account-management/private-get_access_log" /><br />
        /// Endpoint:<br />
        /// POST /api/v2/private/get_access_log
        /// </para>
        /// </summary>
        /// <param name="offset">["<c>offset</c>"] Offset</param>
        /// <param name="limit">["<c>count</c>"] Limit</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<CoinbaseDerivativesAccessLogEntry[]>> GetAccessLogAsync(
            int? offset = null,
            int? limit = null,
            CancellationToken ct = default);

        /// <summary>
        /// Get leverage for a symbol or list symbols with custom leverage overrides
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.cdp.coinbase.com/api-reference/account-management/private-get_leverage" /><br />
        /// Endpoint:<br />
        /// POST /api/v2/private/get_leverage
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>instrument_name</c>"] Symbol</param>
        /// <param name="subaccountId">["<c>subaccount_id</c>"] Subaccount Id</param>
        /// <param name="isolated">["<c>isolated</c>"] Isolated</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<CoinbaseDerivativesLeverageDetails[]>> GetLeverageAsync(
            string? symbol = null,
            long? subaccountId = null,
            bool? isolated = null,
            CancellationToken ct = default);

        /// <summary>
        /// Get Portfolio Margin Parameters
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.cdp.coinbase.com/api-reference/account-management/private-get_pme_params" /><br />
        /// Endpoint:<br />
        /// POST /api/v2/private/get_pme_params
        /// </para>
        /// </summary>
        /// <param name="asset">["<c>currency</c>"] Asset</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<CoinbaseDerivativesPortfolioMarginParameters>> GetPortfolioMarginParametersAsync(
            string asset,
            CancellationToken ct = default);

        /// <summary>
        /// Get Risk Profile
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.cdp.coinbase.com/api-reference/account-management/private-get_risk_profile" /><br />
        /// Endpoint:<br />
        /// POST /api/v2/private/get_risk_profile
        /// </para>
        /// </summary>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<CoinbaseDerivativesRiskProfile>> GetRiskProfileAsync(
            CancellationToken ct = default);

        /// <summary>
        /// Get Subaccounts
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.cdp.coinbase.com/api-reference/account-management/private-get_subaccounts" /><br />
        /// Endpoint:<br />
        /// POST /api/v2/private/get_subaccounts
        /// </para>
        /// </summary>
        /// <param name="withPortfolio">["<c>with_portfolio</c>"] With Portfolio</param>
        /// <param name="includeIsolated">["<c>include_isolated</c>"] Include Isolated</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<CoinbaseDerivativesSubaccount[]>> GetSubaccountsAsync(
            bool? withPortfolio = null,
            bool? includeIsolated = null,
            CancellationToken ct = default);

        /// <summary>
        /// Get Subaccounts Details
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.cdp.coinbase.com/api-reference/account-management/private-get_subaccounts_details" /><br />
        /// Endpoint:<br />
        /// POST /api/v2/private/get_subaccounts_details
        /// </para>
        /// </summary>
        /// <param name="asset">["<c>currency</c>"] Asset</param>
        /// <param name="withOpenOrders">["<c>with_open_orders</c>"] With Open Orders</param>
        /// <param name="includeIsolated">["<c>include_isolated</c>"] Include Isolated</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<CoinbaseDerivativesSubaccountDetails[]>> GetSubaccountsDetailsAsync(
            string asset,
            bool? withOpenOrders = null,
            bool? includeIsolated = null,
            CancellationToken ct = default);

        /// <summary>
        /// Get Trading Limits
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.cdp.coinbase.com/api-reference/account-management/private-get_trading_limits" /><br />
        /// Endpoint:<br />
        /// POST /api/v2/private/get_trading_limits
        /// </para>
        /// </summary>
        /// <param name="asset">["<c>currency</c>"] Asset</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<CoinbaseDerivativesTradingLimits>> GetTradingLimitsAsync(
            string asset,
            CancellationToken ct = default);

        /// <summary>
        /// Get Transaction Log
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.cdp.coinbase.com/api-reference/account-management/private-get_transaction_log" /><br />
        /// Endpoint:<br />
        /// POST /api/v2/private/get_transaction_log
        /// </para>
        /// </summary>
        /// <param name="asset">["<c>currency</c>"] Asset</param>
        /// <param name="startTime">["<c>start_timestamp</c>"] Start Time</param>
        /// <param name="endTime">["<c>end_timestamp</c>"] End Time</param>
        /// <param name="subaccountId">["<c>subaccount_id</c>"] Subaccount Id</param>
        /// <param name="query">["<c>query</c>"] Query</param>
        /// <param name="continuation">["<c>continuation</c>"] Continuation</param>
        /// <param name="limit">["<c>count</c>"] Limit</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<CoinbaseDerivativesTransactionLog>> GetTransactionLogAsync(
            string asset,
            DateTime startTime,
            DateTime endTime,
            long? subaccountId = null,
            string? query = null,
            long? continuation = null,
            int? limit = null,
            CancellationToken ct = default);

        /// <summary>
        /// Get User Locks
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.cdp.coinbase.com/api-reference/account-management/private-get_user_locks" /><br />
        /// Endpoint:<br />
        /// POST /api/v2/private/get_user_locks
        /// </para>
        /// </summary>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<CoinbaseDerivativesUserLock[]>> GetUserLocksAsync(
            CancellationToken ct = default);

        /// <summary>
        /// Simulate Portfolio Margin
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.cdp.coinbase.com/api-reference/account-management/private-simulate" /><br />
        /// Endpoint:<br />
        /// POST /api/v2/private/pme/simulate
        /// </para>
        /// </summary>
        /// <param name="asset">["<c>currency</c>"] Asset</param>
        /// <param name="addPositions">["<c>add_positions</c>"] Add Positions</param>
        /// <param name="simulatedPositions">["<c>simulated_positions</c>"] Simulated Positions</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<CoinbaseDerivativesPortfolioMarginSimulation>> SimulatePortfolioMarginAsync(
            string asset,
            bool? addPositions = null,
            string? simulatedPositions = null,
            CancellationToken ct = default);

        /// <summary>
        /// Simulate Portfolio
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.cdp.coinbase.com/api-reference/account-management/private-simulate_portfolio" /><br />
        /// Endpoint:<br />
        /// POST /api/v2/private/simulate_portfolio
        /// </para>
        /// </summary>
        /// <param name="asset">["<c>currency</c>"] Asset</param>
        /// <param name="addPositions">["<c>add_positions</c>"] Add Positions</param>
        /// <param name="simulatedPositions">["<c>simulated_positions</c>"] Simulated Positions</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<CoinbaseDerivativesPortfolioSimulation>> SimulatePortfolioAsync(
            string asset,
            bool? addPositions = null,
            string? simulatedPositions = null,
            CancellationToken ct = default);

        /// <summary>
        /// Get Announcements
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.cdp.coinbase.com/api-reference/account-management/public-get_announcements" /><br />
        /// Endpoint:<br />
        /// POST /api/v2/public/get_announcements
        /// </para>
        /// </summary>
        /// <param name="startTime">["<c>start_timestamp</c>"] Start Time</param>
        /// <param name="limit">["<c>count</c>"] Limit</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<CoinbaseDerivativesAnnouncement[]>> GetAnnouncementsAsync(
            DateTime? startTime = null,
            int? limit = null,
            CancellationToken ct = default);
    }
}
