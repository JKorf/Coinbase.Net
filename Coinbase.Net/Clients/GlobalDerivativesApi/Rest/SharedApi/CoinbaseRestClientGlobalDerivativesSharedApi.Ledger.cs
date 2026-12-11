using Coinbase.Net.Objects.Models;
using CryptoExchange.Net.Objects;
using CryptoExchange.Net.SharedApis;
using System;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Coinbase.Net.Clients.GlobalDerivativesApi
{
    internal partial class CoinbaseRestClientGlobalDerivativesSharedApi
    {
        #region Get Ledger

        public GetLedgerOptions GetLedgerOptions { get; } = new GetLedgerOptions(_exchangeName, false, true, true, 1000)
        { ParameterRuleOverrides = [RequestParameterRuleOverride<GetLedgerRequest>.Required(x => x.Asset)] };

        async Task<IExchangeCallResult<SharedLedgerEntry[]>> IGetLedger.GetLedgerAsync(GetLedgerRequest request, PageRequest? pageRequest, CancellationToken ct)
            => await GetLedgerAsync(request, pageRequest, ct).ConfigureAwait(false);

        public async Task<HttpResult<SharedLedgerEntry[]>> GetLedgerAsync(GetLedgerRequest request, PageRequest? pageRequest, CancellationToken ct)
        {
            var validationError = GetLedgerOptions.ValidateRequest(request, this);
            if (validationError != null)
                return HttpResult.Fail<SharedLedgerEntry[]>(Exchange, validationError);

            var endTime = request.EndTime ?? pageRequest?.EndTime ?? DateTime.UtcNow;
            var startTime = request.StartTime ?? endTime.AddDays(-7);
            long? continuation = long.TryParse(pageRequest?.Cursor, NumberStyles.Integer, CultureInfo.InvariantCulture, out var cursor) ? cursor : null;
            var result = await _api.Account.GetTransactionLogAsync(CoinbaseExchange.AssetAliases.CommonToExchangeName(request.Asset!.ToUpperInvariant()), startTime, endTime, continuation: continuation, limit: request.Limit ?? 100, ct: ct).ConfigureAwait(false);
            if (!result.Success)
                return HttpResult.Fail<SharedLedgerEntry[]>(result);

            var next = result.Data.Continuation.HasValue ? new PageRequest { Cursor = result.Data.Continuation.Value.ToString(CultureInfo.InvariantCulture), EndTime = endTime } : null;
            return HttpResult.Ok(result, result.Data.Logs.OrderByDescending(x => x.Timestamp).Select(MapLedgerEntry).ToArray(), next);
        }

        private static SharedLedgerEntry MapLedgerEntry(CoinbaseDerivativesTransactionLogEntry entry)
            => new SharedLedgerEntry(
                entry.Asset,
                entry.BalanceChange,
                entry.Type switch
                {
                    "trade" => SharedLedgerEntryType.Trade,
                    "deposit" => SharedLedgerEntryType.Deposit,
                    "withdrawal" => SharedLedgerEntryType.Withdrawal,
                    "transfer" => SharedLedgerEntryType.Transfer,
                    _ => SharedLedgerEntryType.Unknown
                },
                entry.Type,
                entry.Timestamp)
            {
                Id = entry.Id.ToString(CultureInfo.InvariantCulture),
                RelationId = entry.TradeId ?? entry.OrderId
            };

        #endregion
    }
}
