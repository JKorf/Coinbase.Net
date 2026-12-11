using System.Collections.Generic;
using Coinbase.Net.Enums;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Coinbase.Net.Objects.Models
{
    /// <summary>
    /// Global Derivatives subaccount
    /// </summary>
    public record CoinbaseDerivativesSubaccount
    {
        /// <summary>
        /// ["<c>email</c>"] Email
        /// </summary>
        [JsonPropertyName("email")]
        public string Email { get; set; } = string.Empty;

        /// <summary>
        /// ["<c>id</c>"] Id
        /// </summary>
        [JsonPropertyName("id")]
        public long? Id { get; set; }

        /// <summary>
        /// ["<c>is_password</c>"] Is Password
        /// </summary>
        [JsonPropertyName("is_password")]
        public bool? IsPassword { get; set; }

        /// <summary>
        /// ["<c>isolated</c>"] Isolated
        /// </summary>
        [JsonPropertyName("isolated")]
        public bool? Isolated { get; set; }

        /// <summary>
        /// ["<c>isolated_margin_instrument</c>"] Isolated Margin Instrument
        /// </summary>
        [JsonPropertyName("isolated_margin_instrument")]
        public string? IsolatedMarginInstrument { get; set; }

        /// <summary>
        /// ["<c>login_enabled</c>"] Login Enabled
        /// </summary>
        [JsonPropertyName("login_enabled")]
        public bool? LoginEnabled { get; set; }

        /// <summary>
        /// ["<c>margin_model</c>"] Margin Model
        /// </summary>
        [JsonPropertyName("margin_model")]
        public string? MarginModel { get; set; }

        /// <summary>
        /// ["<c>not_confirmed_email</c>"] Not Confirmed Email
        /// </summary>
        [JsonPropertyName("not_confirmed_email")]
        public string? NotConfirmedEmail { get; set; }

        /// <summary>
        /// ["<c>portfolio</c>"] Portfolio
        /// </summary>
        [JsonPropertyName("portfolio")]
        public Dictionary<string, CoinbaseDerivativesCurrencyPortfolio>? Portfolio { get; set; }

        /// <summary>
        /// ["<c>proof_id</c>"] Proof Id
        /// </summary>
        [JsonPropertyName("proof_id")]
        public string? ProofId { get; set; }

        /// <summary>
        /// ["<c>proof_id_signature</c>"] Proof Id Signature
        /// </summary>
        [JsonPropertyName("proof_id_signature")]
        public string? ProofIdSignature { get; set; }

        /// <summary>
        /// ["<c>receive_notifications</c>"] Receive Notifications
        /// </summary>
        [JsonPropertyName("receive_notifications")]
        public bool? ReceiveNotifications { get; set; }

        /// <summary>
        /// ["<c>security_keys_assignments</c>"] Security Keys Assignments
        /// </summary>
        [JsonPropertyName("security_keys_assignments")]
        public JsonElement[]? SecurityKeysAssignments { get; set; }

        /// <summary>
        /// ["<c>security_keys_enabled</c>"] Security Keys Enabled
        /// </summary>
        [JsonPropertyName("security_keys_enabled")]
        public bool? SecurityKeysEnabled { get; set; }

        /// <summary>
        /// ["<c>system_name</c>"] System Name
        /// </summary>
        [JsonPropertyName("system_name")]
        public string SystemName { get; set; } = string.Empty;

        /// <summary>
        /// ["<c>type</c>"] Type
        /// </summary>
        [JsonPropertyName("type")]
        public CoinbaseDerivativesAccountType? Type { get; set; }

        /// <summary>
        /// ["<c>username</c>"] Username
        /// </summary>
        [JsonPropertyName("username")]
        public string Username { get; set; } = string.Empty;
    }
}
