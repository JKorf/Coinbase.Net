using Coinbase.Net.Enums;
using System.Text.Json.Serialization;

namespace Coinbase.Net.Objects.Models
{
    /// <summary>
    /// Global Derivatives asset
    /// </summary>
    public record CoinbaseDerivativesAsset
    {
        /// <summary>
        /// ["<c>apr</c>"] Apr
        /// </summary>
        [JsonPropertyName("apr")]
        public decimal? Apr { get; set; }

        /// <summary>
        /// ["<c>coin_type</c>"] Coin Type
        /// </summary>
        [JsonPropertyName("coin_type")]
        public CoinbaseDerivativesAssetsCoinType? CoinType { get; set; }

        /// <summary>
        /// ["<c>currency</c>"] Asset
        /// </summary>
        [JsonPropertyName("currency")]
        public string Asset { get; set; } = string.Empty;

        /// <summary>
        /// ["<c>currency_long</c>"] Currency Long
        /// </summary>
        [JsonPropertyName("currency_long")]
        public string CurrencyLong { get; set; } = string.Empty;

        /// <summary>
        /// ["<c>currency_uuid</c>"] Currency Uuid
        /// </summary>
        [JsonPropertyName("currency_uuid")]
        public string? CurrencyUuid { get; set; }

        /// <summary>
        /// ["<c>decimals</c>"] Decimals
        /// </summary>
        [JsonPropertyName("decimals")]
        public long? Decimals { get; set; }

        /// <summary>
        /// ["<c>in_cross_collateral_pool</c>"] In Cross Collateral Pool
        /// </summary>
        [JsonPropertyName("in_cross_collateral_pool")]
        public bool? InCrossCollateralPool { get; set; }

        /// <summary>
        /// ["<c>min_confirmations</c>"] Min Confirmations
        /// </summary>
        [JsonPropertyName("min_confirmations")]
        public long? MinConfirmations { get; set; }

        /// <summary>
        /// ["<c>min_withdrawal_fee</c>"] Min Withdrawal Fee
        /// </summary>
        [JsonPropertyName("min_withdrawal_fee")]
        public decimal? MinWithdrawalFee { get; set; }

        /// <summary>
        /// ["<c>network_currency</c>"] Network Asset
        /// </summary>
        [JsonPropertyName("network_currency")]
        public string? NetworkAsset { get; set; }

        /// <summary>
        /// ["<c>network_fee</c>"] Network Fee
        /// </summary>
        [JsonPropertyName("network_fee")]
        public decimal? NetworkFee { get; set; }

        /// <summary>
        /// ["<c>withdrawal_fee</c>"] Withdrawal Fee
        /// </summary>
        [JsonPropertyName("withdrawal_fee")]
        public decimal? WithdrawalFee { get; set; }

        /// <summary>
        /// ["<c>withdrawal_priorities</c>"] Withdrawal Priorities
        /// </summary>
        [JsonPropertyName("withdrawal_priorities")]
        public CoinbaseDerivativesKeyNumberPair[]? WithdrawalPriorities { get; set; }
    }
}
