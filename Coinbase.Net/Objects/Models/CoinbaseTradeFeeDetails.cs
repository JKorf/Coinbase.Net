using CryptoExchange.Net.Converters.SystemTextJson;
using System.Text.Json.Serialization;

namespace Coinbase.Net.Objects.Models
{
    /// <summary>
    /// Fee breakdown for an Advanced Trade fill
    /// </summary>
    [SerializationModel]
    public record CoinbaseTradeFeeDetails
    {
        /// <summary>
        /// ["<c>total_commission</c>"] Total fee
        /// </summary>
        [JsonPropertyName("total_commission")]
        public decimal? TotalFee { get; set; }
        /// <summary>
        /// ["<c>gst_commission</c>"] GST fee
        /// </summary>
        [JsonPropertyName("gst_commission")]
        public decimal? GstFee { get; set; }
        /// <summary>
        /// ["<c>withholding_commission</c>"] Withholding fee
        /// </summary>
        [JsonPropertyName("withholding_commission")]
        public decimal? WithholdingFee { get; set; }
        /// <summary>
        /// ["<c>client_commission</c>"] Client fee
        /// </summary>
        [JsonPropertyName("client_commission")]
        public decimal? ClientFee { get; set; }
        /// <summary>
        /// ["<c>venue_commission</c>"] Venue fee
        /// </summary>
        [JsonPropertyName("venue_commission")]
        public decimal? VenueFee { get; set; }
        /// <summary>
        /// ["<c>regulatory_commission</c>"] Regulatory fee
        /// </summary>
        [JsonPropertyName("regulatory_commission")]
        public decimal? RegulatoryFee { get; set; }
        /// <summary>
        /// ["<c>clearing_commission</c>"] Clearing fee
        /// </summary>
        [JsonPropertyName("clearing_commission")]
        public decimal? ClearingFee { get; set; }
    }
}
