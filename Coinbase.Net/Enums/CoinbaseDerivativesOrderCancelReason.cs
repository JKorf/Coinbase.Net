using System.Text.Json.Serialization;
using CryptoExchange.Net.Attributes;
using CryptoExchange.Net.Converters.SystemTextJson;

namespace Coinbase.Net.Enums
{
    /// <summary>
    /// Global Derivatives order cancel reason
    /// </summary>
    [JsonConverter(typeof(EnumConverter<CoinbaseDerivativesOrderCancelReason>))]
    public enum CoinbaseDerivativesOrderCancelReason
    {
        /// <summary>
        /// ["<c>user_request</c>"] User Request
        /// </summary>
        [Map("user_request")]
        UserRequest,
        /// <summary>
        /// ["<c>autoliquidation</c>"] Autoliquidation
        /// </summary>
        [Map("autoliquidation")]
        Autoliquidation,
        /// <summary>
        /// ["<c>cancel_on_disconnect</c>"] Cancel On Disconnect
        /// </summary>
        [Map("cancel_on_disconnect")]
        CancelOnDisconnect,
        /// <summary>
        /// ["<c>risk_mitigation</c>"] Risk Mitigation
        /// </summary>
        [Map("risk_mitigation")]
        RiskMitigation,
        /// <summary>
        /// ["<c>pme_risk_reduction</c>"] Pme Risk Reduction
        /// </summary>
        [Map("pme_risk_reduction")]
        PmeRiskReduction,
        /// <summary>
        /// ["<c>pme_account_locked</c>"] Pme Account Locked
        /// </summary>
        [Map("pme_account_locked")]
        PmeAccountLocked,
        /// <summary>
        /// ["<c>position_locked</c>"] Position Locked
        /// </summary>
        [Map("position_locked")]
        PositionLocked,
        /// <summary>
        /// ["<c>mmp_trigger</c>"] Mmp Trigger
        /// </summary>
        [Map("mmp_trigger")]
        MmpTrigger,
        /// <summary>
        /// ["<c>mmp_config_curtailment</c>"] Mmp Config Curtailment
        /// </summary>
        [Map("mmp_config_curtailment")]
        MmpConfigCurtailment,
        /// <summary>
        /// ["<c>edit_post_only_reject</c>"] Edit Post Only Reject
        /// </summary>
        [Map("edit_post_only_reject")]
        EditPostOnlyReject,
        /// <summary>
        /// ["<c>oco_other_closed</c>"] Oco Other Closed
        /// </summary>
        [Map("oco_other_closed")]
        OcoOtherClosed,
        /// <summary>
        /// ["<c>oto_primary_closed</c>"] Oto Primary Closed
        /// </summary>
        [Map("oto_primary_closed")]
        OtoPrimaryClosed,
        /// <summary>
        /// ["<c>settlement</c>"] Settlement
        /// </summary>
        [Map("settlement")]
        Settlement
    }
}
