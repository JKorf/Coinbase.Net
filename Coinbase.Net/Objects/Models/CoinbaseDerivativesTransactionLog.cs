using Coinbase.Net.Enums;
using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Coinbase.Net.Objects.Models
{
    /// <summary>
    /// Page of account transactions
    /// </summary>
    public record CoinbaseDerivativesTransactionLog
    {
        /// <summary>
        /// ["<c>continuation</c>"] Continuation for the next page
        /// </summary>
        [JsonPropertyName("continuation")]
        public long? Continuation { get; set; }

        /// <summary>
        /// ["<c>logs</c>"] Logs
        /// </summary>
        [JsonPropertyName("logs")]
        public CoinbaseDerivativesTransactionLogEntry[] Logs { get; set; } = [];
    }

    /// <summary>
    /// Account transaction and resulting balance
    /// </summary>
    public record CoinbaseDerivativesTransactionLogEntry
    {
        /// <summary>
        /// ["<c>id</c>"] Id
        /// </summary>
        [JsonPropertyName("id")]
        public long Id { get; set; }

        /// <summary>
        /// ["<c>currency</c>"] Asset
        /// </summary>
        [JsonPropertyName("currency")]
        public string Asset { get; set; } = string.Empty;

        /// <summary>
        /// ["<c>timestamp</c>"] Timestamp
        /// </summary>
        [JsonPropertyName("timestamp")]
        public DateTime Timestamp { get; set; }

        /// <summary>
        /// ["<c>user_id</c>"] User id
        /// </summary>
        [JsonPropertyName("user_id")]
        public long UserId { get; set; }

        /// <summary>
        /// ["<c>username</c>"] Username
        /// </summary>
        [JsonPropertyName("username")]
        public string? Username { get; set; }

        /// <summary>
        /// ["<c>commission</c>"] Commission
        /// </summary>
        [JsonPropertyName("commission")]
        public decimal? FeeQuantity { get; set; }

        /// <summary>
        /// ["<c>cashflow</c>"] Cashflow
        /// </summary>
        [JsonPropertyName("cashflow")]
        public decimal CashFlow { get; set; }

        /// <summary>
        /// ["<c>balance</c>"] Balance
        /// </summary>
        [JsonPropertyName("balance")]
        public decimal Balance { get; set; }

        /// <summary>
        /// ["<c>change</c>"] Change
        /// </summary>
        [JsonPropertyName("change")]
        public decimal BalanceChange { get; set; }

        /// <summary>
        /// ["<c>user_seq</c>"] Per-user ledger sequence number
        /// </summary>
        [JsonPropertyName("user_seq")]
        public long? UserSequence { get; set; }

        /// <summary>
        /// ["<c>type</c>"] Type
        /// </summary>
        [JsonPropertyName("type")]
        public string Type { get; set; } = string.Empty;

        /// <summary>
        /// ["<c>role</c>"] Role
        /// </summary>
        [JsonPropertyName("role")]
        public CoinbaseDerivativesTransactionRole? Role { get; set; }

        /// <summary>
        /// ["<c>info</c>"] Info
        /// </summary>
        [JsonPropertyName("info")]
        public JsonElement? Info { get; set; }

        /// <summary>
        /// ["<c>equity</c>"] Equity
        /// </summary>
        [JsonPropertyName("equity")]
        public decimal? Equity { get; set; }

        /// <summary>
        /// ["<c>mark_price</c>"] Mark price
        /// </summary>
        [JsonPropertyName("mark_price")]
        public decimal? MarkPrice { get; set; }

        /// <summary>
        /// ["<c>settlement_price</c>"] Settlement price
        /// </summary>
        [JsonPropertyName("settlement_price")]
        public decimal? SettlementPrice { get; set; }

        /// <summary>
        /// ["<c>index_price</c>"] Index price
        /// </summary>
        [JsonPropertyName("index_price")]
        public decimal? IndexPrice { get; set; }

        /// <summary>
        /// ["<c>instrument_name</c>"] Instrument name
        /// </summary>
        [JsonPropertyName("instrument_name")]
        public string? Symbol { get; set; }

        /// <summary>
        /// ["<c>position</c>"] Position
        /// </summary>
        [JsonPropertyName("position")]
        public decimal? PositionQuantity { get; set; }

        /// <summary>
        /// ["<c>side</c>"] Side
        /// </summary>
        [JsonPropertyName("side")]
        public string? Side { get; set; }

        /// <summary>
        /// ["<c>amount</c>"] Quantity
        /// </summary>
        [JsonPropertyName("amount")]
        public decimal? Quantity { get; set; }

        /// <summary>
        /// ["<c>price</c>"] Price
        /// </summary>
        [JsonPropertyName("price")]
        public decimal? Price { get; set; }

        /// <summary>
        /// ["<c>price_currency</c>"] Price asset
        /// </summary>
        [JsonPropertyName("price_currency")]
        public string? PriceAsset { get; set; }

        /// <summary>
        /// ["<c>trade_id</c>"] Trade id
        /// </summary>
        [JsonPropertyName("trade_id")]
        public string? TradeId { get; set; }

        /// <summary>
        /// ["<c>order_id</c>"] Order id
        /// </summary>
        [JsonPropertyName("order_id")]
        public string? OrderId { get; set; }

        /// <summary>
        /// ["<c>user_role</c>"] User role
        /// </summary>
        [JsonPropertyName("user_role")]
        public CoinbaseDerivativesTransactionTradeRole? UserRole { get; set; }

        /// <summary>
        /// ["<c>fee_role</c>"] Fee role
        /// </summary>
        [JsonPropertyName("fee_role")]
        public CoinbaseDerivativesTransactionTradeRole? FeeRole { get; set; }

        /// <summary>
        /// ["<c>profit_as_cashflow</c>"] Profit as cashflow
        /// </summary>
        [JsonPropertyName("profit_as_cashflow")]
        public bool? ProfitAsCashflow { get; set; }

        /// <summary>
        /// ["<c>interest_pl</c>"] Interest pl
        /// </summary>
        [JsonPropertyName("interest_pl")]
        public decimal? InterestProfitLoss { get; set; }

        /// <summary>
        /// ["<c>block_rfq_id</c>"] Block rfq id
        /// </summary>
        [JsonPropertyName("block_rfq_id")]
        public long? BlockRfqId { get; set; }

        /// <summary>
        /// ["<c>ip</c>"] Ip
        /// </summary>
        [JsonPropertyName("ip")]
        public string? IpAddress { get; set; }

        /// <summary>
        /// ["<c>starbase_match_id</c>"] Starbase match id
        /// </summary>
        [JsonPropertyName("starbase_match_id")]
        public long? StarbaseMatchId { get; set; }

        /// <summary>
        /// ["<c>starbase_order_id</c>"] Starbase order id
        /// </summary>
        [JsonPropertyName("starbase_order_id")]
        public long? StarbaseOrderId { get; set; }

        /// <summary>
        /// ["<c>starbase_timestamp</c>"] Starbase timestamp
        /// </summary>
        [JsonPropertyName("starbase_timestamp")]
        public long? StarbaseTimestampNanoseconds { get; set; }

        /// <summary>
        /// ["<c>session_rpl</c>"] Session rpl
        /// </summary>
        [JsonPropertyName("session_rpl")]
        public decimal? RealizedSessionProfitLoss { get; set; }

        /// <summary>
        /// ["<c>session_upl</c>"] Session upl
        /// </summary>
        [JsonPropertyName("session_upl")]
        public decimal? UnrealizedSessionProfitLoss { get; set; }

        /// <summary>
        /// ["<c>total_interest_pl</c>"] Total interest pl
        /// </summary>
        [JsonPropertyName("total_interest_pl")]
        public decimal? TotalInterestProfitLoss { get; set; }

        /// <summary>
        /// ["<c>contracts</c>"] Contracts
        /// </summary>
        [JsonPropertyName("contracts")]
        public decimal? ContractQuantity { get; set; }
    }
}
