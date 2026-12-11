using Coinbase.Net.Enums;
using System;
using System.Text.Json.Serialization;

namespace Coinbase.Net.Objects.Models
{
    /// <summary>
    /// Global Derivatives settlement
    /// </summary>
    public record CoinbaseDerivativesSettlement
    {
        /// <summary>
        /// ["<c>funded</c>"] Funded
        /// </summary>
        [JsonPropertyName("funded")]
        public decimal? Funded { get; set; }

        /// <summary>
        /// ["<c>funding</c>"] Funding
        /// </summary>
        [JsonPropertyName("funding")]
        public decimal? Funding { get; set; }

        /// <summary>
        /// ["<c>index_price</c>"] Index Price
        /// </summary>
        [JsonPropertyName("index_price")]
        public decimal? IndexPrice { get; set; }

        /// <summary>
        /// ["<c>instrument_name</c>"] Symbol
        /// </summary>
        [JsonPropertyName("instrument_name")]
        public string Symbol { get; set; } = string.Empty;

        /// <summary>
        /// ["<c>mark_price</c>"] Mark Price
        /// </summary>
        [JsonPropertyName("mark_price")]
        public decimal? MarkPrice { get; set; }

        /// <summary>
        /// ["<c>position</c>"] Position
        /// </summary>
        [JsonPropertyName("position")]
        public decimal? Position { get; set; }

        /// <summary>
        /// ["<c>profit_loss</c>"] Profit Loss
        /// </summary>
        [JsonPropertyName("profit_loss")]
        public decimal? ProfitLoss { get; set; }

        /// <summary>
        /// ["<c>session_bankruptcy</c>"] Session Bankruptcy
        /// </summary>
        [JsonPropertyName("session_bankruptcy")]
        public decimal? SessionBankruptcy { get; set; }

        /// <summary>
        /// ["<c>session_profit_loss</c>"] Session Profit Loss
        /// </summary>
        [JsonPropertyName("session_profit_loss")]
        public decimal? SessionProfitLoss { get; set; }

        /// <summary>
        /// ["<c>session_tax</c>"] Session Tax
        /// </summary>
        [JsonPropertyName("session_tax")]
        public decimal? SessionTax { get; set; }

        /// <summary>
        /// ["<c>session_tax_rate</c>"] Session Tax Rate
        /// </summary>
        [JsonPropertyName("session_tax_rate")]
        public decimal? SessionTaxRate { get; set; }

        /// <summary>
        /// ["<c>socialized</c>"] Socialized
        /// </summary>
        [JsonPropertyName("socialized")]
        public decimal? Socialized { get; set; }

        /// <summary>
        /// ["<c>timestamp</c>"] Timestamp
        /// </summary>
        [JsonPropertyName("timestamp")]
        public DateTime? Timestamp { get; set; }

        /// <summary>
        /// ["<c>type</c>"] Type
        /// </summary>
        [JsonPropertyName("type")]
        public CoinbaseDerivativesSettlementType? Type { get; set; }
    }
}
