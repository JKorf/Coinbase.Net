using System;
using Coinbase.Net.Interfaces.Clients.GlobalDerivativesApi;
using Coinbase.Net.Enums;
using Coinbase.Net.Objects.Internal;
using Coinbase.Net.Objects.Models;
using CryptoExchange.Net.Objects;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace Coinbase.Net.Clients.GlobalDerivativesApi
{
    /// <inheritdoc />
    internal class CoinbaseRestClientGlobalDerivativesApiAccount : ICoinbaseRestClientGlobalDerivativesApiAccount
    {
        private static readonly RequestDefinitionCache _definitions = new RequestDefinitionCache();
        private readonly CoinbaseRestClientGlobalDerivativesApi _baseClient;

        internal CoinbaseRestClientGlobalDerivativesApiAccount(CoinbaseRestClientGlobalDerivativesApi baseClient)
        {
            _baseClient = baseClient;
        }

        #region Get Account Summary

        /// <inheritdoc />
        public async Task<HttpResult<CoinbaseDerivativesAccountSummary>> GetAccountSummaryAsync(
            string asset,
            long? subaccountId = null,
            bool? extended = null,
            CancellationToken ct = default)
        {
            var parameters = new Parameters(ParameterSerializationSettings.Default);
            parameters.Add("currency", asset);
            parameters.Add("subaccount_id", subaccountId);
            parameters.Add("extended", extended);
            var request = _definitions.GetOrCreate(HttpMethod.Post, _baseClient.BaseAddress, CoinbaseRestClientGlobalDerivativesApi.ApiPath + "private/get_account_summary");
            var result = await _baseClient.SendAsync<CoinbaseDerivativesAccountSummary>(request, parameters, ct).ConfigureAwait(false);
            return result;
        }

        #endregion

        #region Get Account Summaries

        /// <inheritdoc />
        public async Task<HttpResult<CoinbaseDerivativesAccountSummaries>> GetAccountSummariesAsync(
            long? subaccountId = null,
            bool? extended = null,
            bool? includeIsolated = null,
            CancellationToken ct = default)
        {
            var parameters = new Parameters(ParameterSerializationSettings.Default);
            parameters.Add("subaccount_id", subaccountId);
            parameters.Add("extended", extended);
            parameters.Add("include_isolated", includeIsolated);
            var request = _definitions.GetOrCreate(HttpMethod.Post, _baseClient.BaseAddress, CoinbaseRestClientGlobalDerivativesApi.ApiPath + "private/get_account_summaries");
            var result = await _baseClient.SendAsync<CoinbaseDerivativesAccountSummaries>(request, parameters, ct).ConfigureAwait(false);
            return result;
        }

        #endregion

        #region Change Margin Model

        /// <inheritdoc />
        public async Task<HttpResult<CoinbaseDerivativesMarginChange[]>> ChangeMarginModelAsync(
            CoinbaseDerivativesMarginModel marginModel,
            long? userId = null,
            bool? dryRun = null,
            CancellationToken ct = default)
        {
            var parameters = new Parameters(ParameterSerializationSettings.Default);
            parameters.Add("margin_model", marginModel);
            parameters.Add("user_id", userId);
            parameters.Add("dry_run", dryRun);
            var request = _definitions.GetOrCreate(HttpMethod.Post, _baseClient.BaseAddress, CoinbaseRestClientGlobalDerivativesApi.ApiPath + "private/change_margin_model");
            var result = await _baseClient.SendAsync<CoinbaseDerivativesMarginChange[]>(request, parameters, ct).ConfigureAwait(false);
            return result;
        }

        #endregion

        #region Transfer Between Subaccounts

        /// <inheritdoc />
        public async Task<HttpResult<CoinbaseDerivativesTransfer>> TransferBetweenSubaccountsAsync(
            string asset,
            decimal quantity,
            long destinationId,
            long? sourceId = null,
            string? nonce = null,
            CancellationToken ct = default)
        {
            var parameters = new Parameters(ParameterSerializationSettings.Default);
            parameters.Add("currency", asset);
            parameters.Add("amount", quantity);
            parameters.Add("destination", destinationId);
            parameters.Add("source", sourceId);
            parameters.Add("nonce", nonce);
            var request = _definitions.GetOrCreate(HttpMethod.Post, _baseClient.BaseAddress, CoinbaseRestClientGlobalDerivativesApi.ApiPath + "private/submit_transfer_between_subaccounts");
            var result = await _baseClient.SendAsync<CoinbaseDerivativesTransfer>(request, parameters, ct).ConfigureAwait(false);
            return result;
        }

        #endregion

        #region Get Cancel On Disconnect

        /// <inheritdoc />
        public async Task<HttpResult<bool>> GetCancelOnDisconnectAsync(CancellationToken ct = default)
        {
            var parameters = new Parameters(ParameterSerializationSettings.Default);
            parameters.Add("scope", "account");
            var request = _definitions.GetOrCreate(HttpMethod.Post, _baseClient.BaseAddress, CoinbaseRestClientGlobalDerivativesApi.ApiPath + "private/get_cancel_on_disconnect");
            var result = await _baseClient.SendAsync<CoinbaseDerivativesCancelOnDisconnectStatus>(request, parameters, ct).ConfigureAwait(false);
            if (!result.Success)
                return HttpResult.Fail<bool>(result);

            return HttpResult.Ok(result, result.Data.Enabled);
        }

        #endregion

        #region Get Access Log

        /// <inheritdoc />
        public async Task<HttpResult<CoinbaseDerivativesAccessLogEntry[]>> GetAccessLogAsync(
            int? offset = null,
            int? limit = null,
            CancellationToken ct = default)
        {
            var parameters = new Parameters(ParameterSerializationSettings.Default);
            parameters.Add("offset", offset);
            parameters.Add("count", limit);
            var request = _definitions.GetOrCreate(HttpMethod.Post, _baseClient.BaseAddress, CoinbaseRestClientGlobalDerivativesApi.ApiPath + "private/get_access_log");
            var result = await _baseClient.SendAsync<CoinbaseDerivativesAccessLogEntry[]>(request, parameters, ct).ConfigureAwait(false);
            return result;
        }

        #endregion

        #region Get Leverage

        /// <inheritdoc />
        public async Task<HttpResult<CoinbaseDerivativesLeverageDetails[]>> GetLeverageAsync(
            string? symbol = null,
            long? subaccountId = null,
            bool? isolated = null,
            CancellationToken ct = default)
        {
            var parameters = new Parameters(ParameterSerializationSettings.Default);
            parameters.Add("instrument_name", symbol);
            parameters.Add("subaccount_id", subaccountId);
            parameters.Add("isolated", isolated);
            var request = _definitions.GetOrCreate(HttpMethod.Post, _baseClient.BaseAddress, CoinbaseRestClientGlobalDerivativesApi.ApiPath + "private/get_leverage");
            var result = await _baseClient.SendAsync<CoinbaseDerivativesLeverageResult>(request, parameters, ct).ConfigureAwait(false);
            if (!result.Success)
                return HttpResult.Fail<CoinbaseDerivativesLeverageDetails[]>(result);

            return HttpResult.Ok(result, result.Data.Items);
        }

        #endregion

        #region Get Portfolio Margin Parameters

        /// <inheritdoc />
        public async Task<HttpResult<CoinbaseDerivativesPortfolioMarginParameters>> GetPortfolioMarginParametersAsync(
            string asset,
            CancellationToken ct = default)
        {
            var parameters = new Parameters(ParameterSerializationSettings.Default);
            parameters.Add("currency", asset);
            var request = _definitions.GetOrCreate(HttpMethod.Post, _baseClient.BaseAddress, CoinbaseRestClientGlobalDerivativesApi.ApiPath + "private/get_pme_params");
            var result = await _baseClient.SendAsync<CoinbaseDerivativesPortfolioMarginParameters>(request, parameters, ct).ConfigureAwait(false);
            return result;
        }

        #endregion

        #region Get Risk Profile

        /// <inheritdoc />
        public async Task<HttpResult<CoinbaseDerivativesRiskProfile>> GetRiskProfileAsync(
            CancellationToken ct = default)
        {
            var parameters = new Parameters(ParameterSerializationSettings.Default);
            var request = _definitions.GetOrCreate(HttpMethod.Post, _baseClient.BaseAddress, CoinbaseRestClientGlobalDerivativesApi.ApiPath + "private/get_risk_profile");
            var result = await _baseClient.SendAsync<CoinbaseDerivativesRiskProfile>(request, parameters, ct).ConfigureAwait(false);
            return result;
        }

        #endregion

        #region Get Subaccounts

        /// <inheritdoc />
        public async Task<HttpResult<CoinbaseDerivativesSubaccount[]>> GetSubaccountsAsync(
            bool? withPortfolio = null,
            bool? includeIsolated = null,
            CancellationToken ct = default)
        {
            var parameters = new Parameters(ParameterSerializationSettings.Default);
            parameters.Add("with_portfolio", withPortfolio);
            parameters.Add("include_isolated", includeIsolated);
            var request = _definitions.GetOrCreate(HttpMethod.Post, _baseClient.BaseAddress, CoinbaseRestClientGlobalDerivativesApi.ApiPath + "private/get_subaccounts");
            var result = await _baseClient.SendAsync<CoinbaseDerivativesSubaccount[]>(request, parameters, ct).ConfigureAwait(false);
            return result;
        }

        #endregion

        #region Get Subaccounts Details

        /// <inheritdoc />
        public async Task<HttpResult<CoinbaseDerivativesSubaccountDetails[]>> GetSubaccountsDetailsAsync(
            string asset,
            bool? withOpenOrders = null,
            bool? includeIsolated = null,
            CancellationToken ct = default)
        {
            var parameters = new Parameters(ParameterSerializationSettings.Default);
            parameters.Add("currency", asset);
            parameters.Add("with_open_orders", withOpenOrders);
            parameters.Add("include_isolated", includeIsolated);
            var request = _definitions.GetOrCreate(HttpMethod.Post, _baseClient.BaseAddress, CoinbaseRestClientGlobalDerivativesApi.ApiPath + "private/get_subaccounts_details");
            var result = await _baseClient.SendAsync<CoinbaseDerivativesSubaccountDetails[]>(request, parameters, ct).ConfigureAwait(false);
            return result;
        }

        #endregion

        #region Get Trading Limits

        /// <inheritdoc />
        public async Task<HttpResult<CoinbaseDerivativesTradingLimits>> GetTradingLimitsAsync(
            string asset,
            CancellationToken ct = default)
        {
            var parameters = new Parameters(ParameterSerializationSettings.Default);
            parameters.Add("currency", asset);
            var request = _definitions.GetOrCreate(HttpMethod.Post, _baseClient.BaseAddress, CoinbaseRestClientGlobalDerivativesApi.ApiPath + "private/get_trading_limits");
            var result = await _baseClient.SendAsync<CoinbaseDerivativesTradingLimits>(request, parameters, ct).ConfigureAwait(false);
            return result;
        }

        #endregion

        #region Get Transaction Log

        /// <inheritdoc />
        public async Task<HttpResult<CoinbaseDerivativesTransactionLog>> GetTransactionLogAsync(
            string asset,
            DateTime startTime,
            DateTime endTime,
            long? subaccountId = null,
            string? query = null,
            long? continuation = null,
            int? limit = null,
            CancellationToken ct = default)
        {
            var parameters = new Parameters(ParameterSerializationSettings.Default);
            parameters.Add("currency", asset);
            parameters.Add("start_timestamp", startTime);
            parameters.Add("end_timestamp", endTime);
            parameters.Add("subaccount_id", subaccountId);
            parameters.Add("query", query);
            parameters.Add("continuation", continuation);
            parameters.Add("count", limit);
            var request = _definitions.GetOrCreate(HttpMethod.Post, _baseClient.BaseAddress, CoinbaseRestClientGlobalDerivativesApi.ApiPath + "private/get_transaction_log");
            var result = await _baseClient.SendAsync<CoinbaseDerivativesTransactionLog>(request, parameters, ct).ConfigureAwait(false);
            return result;
        }

        #endregion

        #region Get User Locks

        /// <inheritdoc />
        public async Task<HttpResult<CoinbaseDerivativesUserLock[]>> GetUserLocksAsync(
            CancellationToken ct = default)
        {
            var parameters = new Parameters(ParameterSerializationSettings.Default);
            var request = _definitions.GetOrCreate(HttpMethod.Post, _baseClient.BaseAddress, CoinbaseRestClientGlobalDerivativesApi.ApiPath + "private/get_user_locks");
            var result = await _baseClient.SendAsync<CoinbaseDerivativesUserLock[]>(request, parameters, ct).ConfigureAwait(false);
            return result;
        }

        #endregion

        #region Simulate Portfolio Margin

        /// <inheritdoc />
        public async Task<HttpResult<CoinbaseDerivativesPortfolioMarginSimulation>> SimulatePortfolioMarginAsync(
            string asset,
            bool? addPositions = null,
            string? simulatedPositions = null,
            CancellationToken ct = default)
        {
            var parameters = new Parameters(ParameterSerializationSettings.Default);
            parameters.Add("currency", asset);
            parameters.Add("add_positions", addPositions);
            parameters.Add("simulated_positions", simulatedPositions);
            var request = _definitions.GetOrCreate(HttpMethod.Post, _baseClient.BaseAddress, CoinbaseRestClientGlobalDerivativesApi.ApiPath + "private/pme/simulate");
            var result = await _baseClient.SendAsync<CoinbaseDerivativesPortfolioMarginSimulation>(request, parameters, ct).ConfigureAwait(false);
            return result;
        }

        #endregion

        #region Simulate Portfolio

        /// <inheritdoc />
        public async Task<HttpResult<CoinbaseDerivativesPortfolioSimulation>> SimulatePortfolioAsync(
            string asset,
            bool? addPositions = null,
            string? simulatedPositions = null,
            CancellationToken ct = default)
        {
            var parameters = new Parameters(ParameterSerializationSettings.Default);
            parameters.Add("currency", asset);
            parameters.Add("add_positions", addPositions);
            parameters.Add("simulated_positions", simulatedPositions);
            var request = _definitions.GetOrCreate(HttpMethod.Post, _baseClient.BaseAddress, CoinbaseRestClientGlobalDerivativesApi.ApiPath + "private/simulate_portfolio");
            var result = await _baseClient.SendAsync<CoinbaseDerivativesPortfolioSimulation>(request, parameters, ct).ConfigureAwait(false);
            return result;
        }

        #endregion

        #region Get Announcements

        /// <inheritdoc />
        public async Task<HttpResult<CoinbaseDerivativesAnnouncement[]>> GetAnnouncementsAsync(
            DateTime? startTime = null,
            int? limit = null,
            CancellationToken ct = default)
        {
            var parameters = new Parameters(ParameterSerializationSettings.Default);
            parameters.Add("start_timestamp", startTime);
            parameters.Add("count", limit);
            var request = _definitions.GetOrCreate(HttpMethod.Post, _baseClient.BaseAddress, CoinbaseRestClientGlobalDerivativesApi.ApiPath + "public/get_announcements");
            var result = await _baseClient.SendAsync<CoinbaseDerivativesAnnouncement[]>(request, parameters, ct).ConfigureAwait(false);
            return result;
        }

        #endregion
    }
}
