using Coinbase.Net.Enums;
using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Coinbase.Net.Objects.Models
{
    /// <summary>
    /// Global Derivatives account summary for one asset
    /// </summary>
    public record CoinbaseDerivativesAccountSummary : CoinbaseDerivativesAssetSummary
    {
        /// <summary>
        /// ["<c>block_rfq_self_match_prevention</c>"] Block Rfq Self Match Prevention
        /// </summary>
        [JsonPropertyName("block_rfq_self_match_prevention")]
        public bool? BlockRfqSelfMatchPrevention { get; set; }

        /// <summary>
        /// ["<c>creation_timestamp</c>"] Create Time
        /// </summary>
        [JsonPropertyName("creation_timestamp")]
        public DateTime? CreateTime { get; set; }

        /// <summary>
        /// ["<c>email</c>"] Email
        /// </summary>
        [JsonPropertyName("email")]
        public string? Email { get; set; }

        /// <summary>
        /// ["<c>id</c>"] Id
        /// </summary>
        [JsonPropertyName("id")]
        public long? Id { get; set; }

        /// <summary>
        /// ["<c>interuser_transfers_enabled</c>"] Interuser Transfers Enabled
        /// </summary>
        [JsonPropertyName("interuser_transfers_enabled")]
        public bool? InteruserTransfersEnabled { get; set; }

        /// <summary>
        /// ["<c>is_direct_access_allowed</c>"] Is Direct Access Allowed
        /// </summary>
        [JsonPropertyName("is_direct_access_allowed")]
        public bool? IsDirectAccessAllowed { get; set; }

        /// <summary>
        /// ["<c>login_enabled</c>"] Login Enabled
        /// </summary>
        [JsonPropertyName("login_enabled")]
        public bool? LoginEnabled { get; set; }

        /// <summary>
        /// ["<c>mmp_enabled</c>"] Market Maker Protection Enabled
        /// </summary>
        [JsonPropertyName("mmp_enabled")]
        public bool? MarketMakerProtectionEnabled { get; set; }

        /// <summary>
        /// ["<c>referrer_id</c>"] Referrer Id
        /// </summary>
        [JsonPropertyName("referrer_id")]
        public string? ReferrerId { get; set; }

        /// <summary>
        /// ["<c>security_keys_enabled</c>"] Security Keys Enabled
        /// </summary>
        [JsonPropertyName("security_keys_enabled")]
        public bool? SecurityKeysEnabled { get; set; }

        /// <summary>
        /// ["<c>self_trading_extended_to_subaccounts</c>"] Self Trading Extended To Subaccounts
        /// </summary>
        [JsonPropertyName("self_trading_extended_to_subaccounts")]
        public JsonElement? SelfTradingExtendedToSubaccounts { get; set; }

        /// <summary>
        /// ["<c>self_trading_reject_mode</c>"] Self Trading Reject Mode
        /// </summary>
        [JsonPropertyName("self_trading_reject_mode")]
        public CoinbaseDerivativesSelfTradeMode? SelfTradingRejectMode { get; set; }

        /// <summary>
        /// ["<c>system_name</c>"] System Name
        /// </summary>
        [JsonPropertyName("system_name")]
        public string? SystemName { get; set; }

        /// <summary>
        /// ["<c>type</c>"] Type
        /// </summary>
        [JsonPropertyName("type")]
        public CoinbaseDerivativesAccountType? Type { get; set; }

        /// <summary>
        /// ["<c>username</c>"] Username
        /// </summary>
        [JsonPropertyName("username")]
        public string? Username { get; set; }
    }

    /// <summary>
    /// Global Derivatives account and per-asset summaries
    /// </summary>
    public record CoinbaseDerivativesAccountSummaries
    {
        /// <summary>
        /// ["<c>affiliate_promotion_fee</c>"] Affiliate Promotion Fee
        /// </summary>
        [JsonPropertyName("affiliate_promotion_fee")]
        public decimal? AffiliatePromotionFee { get; set; }

        /// <summary>
        /// ["<c>block_rfq_self_match_prevention</c>"] Block Rfq Self Match Prevention
        /// </summary>
        [JsonPropertyName("block_rfq_self_match_prevention")]
        public bool? BlockRfqSelfMatchPrevention { get; set; }

        /// <summary>
        /// ["<c>creation_timestamp</c>"] Create Time
        /// </summary>
        [JsonPropertyName("creation_timestamp")]
        public DateTime? CreateTime { get; set; }

        /// <summary>
        /// ["<c>email</c>"] Email
        /// </summary>
        [JsonPropertyName("email")]
        public string? Email { get; set; }

        /// <summary>
        /// ["<c>id</c>"] Id
        /// </summary>
        [JsonPropertyName("id")]
        public long? Id { get; set; }

        /// <summary>
        /// ["<c>interuser_transfers_enabled</c>"] Interuser Transfers Enabled
        /// </summary>
        [JsonPropertyName("interuser_transfers_enabled")]
        public bool? InteruserTransfersEnabled { get; set; }

        /// <summary>
        /// ["<c>isolated_account_summaries</c>"] Isolated Account Summaries
        /// </summary>
        [JsonPropertyName("isolated_account_summaries")]
        public CoinbaseDerivativesIsolatedAccountSummary[]? IsolatedAccountSummaries { get; set; }

        /// <summary>
        /// ["<c>login_enabled</c>"] Login Enabled
        /// </summary>
        [JsonPropertyName("login_enabled")]
        public bool? LoginEnabled { get; set; }

        /// <summary>
        /// ["<c>mmp_enabled</c>"] Market Maker Protection Enabled
        /// </summary>
        [JsonPropertyName("mmp_enabled")]
        public bool? MarketMakerProtectionEnabled { get; set; }

        /// <summary>
        /// ["<c>receive_notifications</c>"] Receive Notifications
        /// </summary>
        [JsonPropertyName("receive_notifications")]
        public bool? ReceiveNotifications { get; set; }

        /// <summary>
        /// ["<c>referrer_id</c>"] Referrer Id
        /// </summary>
        [JsonPropertyName("referrer_id")]
        public string? ReferrerId { get; set; }

        /// <summary>
        /// ["<c>security_keys_enabled</c>"] Security Keys Enabled
        /// </summary>
        [JsonPropertyName("security_keys_enabled")]
        public bool? SecurityKeysEnabled { get; set; }

        /// <summary>
        /// ["<c>self_trading_extended_to_subaccounts</c>"] Self Trading Extended To Subaccounts
        /// </summary>
        [JsonPropertyName("self_trading_extended_to_subaccounts")]
        public JsonElement? SelfTradingExtendedToSubaccounts { get; set; }

        /// <summary>
        /// ["<c>self_trading_reject_mode</c>"] Self Trading Reject Mode
        /// </summary>
        [JsonPropertyName("self_trading_reject_mode")]
        public CoinbaseDerivativesSelfTradeMode? SelfTradingRejectMode { get; set; }

        /// <summary>
        /// ["<c>summaries</c>"] Summaries
        /// </summary>
        [JsonPropertyName("summaries")]
        public CoinbaseDerivativesAssetSummary[] Summaries { get; set; } = [];

        /// <summary>
        /// ["<c>system_name</c>"] System Name
        /// </summary>
        [JsonPropertyName("system_name")]
        public string? SystemName { get; set; }

        /// <summary>
        /// ["<c>trading_products_details</c>"] Trading Products Details
        /// </summary>
        [JsonPropertyName("trading_products_details")]
        public JsonElement? TradingProductsDetails { get; set; }

        /// <summary>
        /// ["<c>type</c>"] Type
        /// </summary>
        [JsonPropertyName("type")]
        public CoinbaseDerivativesAccountType? Type { get; set; }

        /// <summary>
        /// ["<c>username</c>"] Username
        /// </summary>
        [JsonPropertyName("username")]
        public string? Username { get; set; }
    }

    /// <summary>
    /// Summaries for an isolated-margin subaccount
    /// </summary>
    public record CoinbaseDerivativesIsolatedAccountSummary
    {
        /// <summary>
        /// ["<c>id</c>"] Id
        /// </summary>
        [JsonPropertyName("id")]
        public long Id { get; set; }

        /// <summary>
        /// ["<c>summaries</c>"] Summaries
        /// </summary>
        [JsonPropertyName("summaries")]
        public CoinbaseDerivativesAssetSummary[] Summaries { get; set; } = [];
    }
}
