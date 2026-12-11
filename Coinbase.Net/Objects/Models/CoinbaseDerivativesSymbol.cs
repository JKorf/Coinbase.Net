using Coinbase.Net.Converters;
using Coinbase.Net.Enums;
using System;
using System.Text.Json.Serialization;

namespace Coinbase.Net.Objects.Models
{
    /// <summary>
    /// Global Derivatives symbol
    /// </summary>
    public record CoinbaseDerivativesSymbol
    {
        /// <summary>
        /// ["<c>base_currency</c>"] Base Asset
        /// </summary>
        [JsonPropertyName("base_currency")]
        public string BaseAsset { get; set; } = string.Empty;

        /// <summary>
        /// ["<c>base_currency_uuid</c>"] Base Currency Uuid
        /// </summary>
        [JsonPropertyName("base_currency_uuid")]
        public string? BaseCurrencyUuid { get; set; }

        /// <summary>
        /// ["<c>block_trade_commission</c>"] Block Trade Commission
        /// </summary>
        [JsonPropertyName("block_trade_commission")]
        public decimal? BlockTradeCommission { get; set; }

        /// <summary>
        /// ["<c>block_trade_min_trade_amount</c>"] Block Trade Min Trade Quantity
        /// </summary>
        [JsonPropertyName("block_trade_min_trade_amount")]
        public decimal? BlockTradeMinTradeQuantity { get; set; }

        /// <summary>
        /// ["<c>block_trade_tick_size</c>"] Block Trade Tick Size
        /// </summary>
        [JsonPropertyName("block_trade_tick_size")]
        public decimal? BlockTradeTickSize { get; set; }

        /// <summary>
        /// ["<c>contract_size</c>"] Contract Size
        /// </summary>
        [JsonPropertyName("contract_size")]
        public decimal? ContractSize { get; set; }

        /// <summary>
        /// ["<c>counter_currency</c>"] Counter Asset
        /// </summary>
        [JsonPropertyName("counter_currency")]
        public string? CounterAsset { get; set; }

        /// <summary>
        /// ["<c>creation_timestamp</c>"] Create Time
        /// </summary>
        [JsonPropertyName("creation_timestamp")]
        public DateTime? CreateTime { get; set; }

        /// <summary>
        /// ["<c>expiration_timestamp</c>"] Expiration Time
        /// </summary>
        [JsonPropertyName("expiration_timestamp")]
        [JsonConverter(typeof(CoinbaseDerivativesExpirationTimeConverter))]
        public DateTime? ExpirationTime { get; set; }

        /// <summary>
        /// ["<c>future_type</c>"] Future Type
        /// </summary>
        [JsonPropertyName("future_type")]
        public CoinbaseDerivativesSymbolFutureType? FutureType { get; set; }

        /// <summary>
        /// ["<c>index_id</c>"] Index Id
        /// </summary>
        [JsonPropertyName("index_id")]
        public long? IndexId { get; set; }

        /// <summary>
        /// ["<c>instrument_id</c>"] Symbol Id
        /// </summary>
        [JsonPropertyName("instrument_id")]
        public long? SymbolId { get; set; }

        /// <summary>
        /// ["<c>instrument_name</c>"] Symbol
        /// </summary>
        [JsonPropertyName("instrument_name")]
        public string Symbol { get; set; } = string.Empty;

        /// <summary>
        /// ["<c>instrument_type</c>"] Instrument Type
        /// </summary>
        [JsonPropertyName("instrument_type")]
        public string? InstrumentType { get; set; }

        /// <summary>
        /// ["<c>is_active</c>"] Is Active
        /// </summary>
        [JsonPropertyName("is_active")]
        public bool? IsActive { get; set; }

        /// <summary>
        /// ["<c>is_cbe_routed</c>"] Is Cbe Routed
        /// </summary>
        [JsonPropertyName("is_cbe_routed")]
        public bool? IsCbeRouted { get; set; }

        /// <summary>
        /// ["<c>is_csr</c>"] Is Csr
        /// </summary>
        [JsonPropertyName("is_csr")]
        public bool? IsCsr { get; set; }

        /// <summary>
        /// ["<c>kind</c>"] Kind
        /// </summary>
        [JsonPropertyName("kind")]
        public CoinbaseDerivativesSymbolKind? Kind { get; set; }

        /// <summary>
        /// ["<c>lot_size</c>"] Lot Size
        /// </summary>
        [JsonPropertyName("lot_size")]
        public decimal? LotSize { get; set; }

        /// <summary>
        /// ["<c>maker_commission</c>"] Maker Commission
        /// </summary>
        [JsonPropertyName("maker_commission")]
        public decimal? MakerCommission { get; set; }

        /// <summary>
        /// ["<c>max_leverage</c>"] Max Leverage
        /// </summary>
        [JsonPropertyName("max_leverage")]
        public long? MaxLeverage { get; set; }

        /// <summary>
        /// ["<c>max_liquidation_commission</c>"] Max Liquidation Commission
        /// </summary>
        [JsonPropertyName("max_liquidation_commission")]
        public decimal? MaxLiquidationCommission { get; set; }

        /// <summary>
        /// ["<c>min_trade_amount</c>"] Min Trade Quantity
        /// </summary>
        [JsonPropertyName("min_trade_amount")]
        public decimal? MinTradeQuantity { get; set; }

        /// <summary>
        /// ["<c>option_type</c>"] Option Type
        /// </summary>
        [JsonPropertyName("option_type")]
        public CoinbaseDerivativesSymbolOptionType? OptionType { get; set; }

        /// <summary>
        /// ["<c>price_index</c>"] Index Name
        /// </summary>
        [JsonPropertyName("price_index")]
        public string IndexName { get; set; } = string.Empty;

        /// <summary>
        /// ["<c>product_group</c>"] Product Group
        /// </summary>
        [JsonPropertyName("product_group")]
        public CoinbaseDerivativesSymbolProductGroup? ProductGroup { get; set; }

        /// <summary>
        /// ["<c>qty_tick_size</c>"] Qty Tick Size
        /// </summary>
        [JsonPropertyName("qty_tick_size")]
        public decimal? QtyTickSize { get; set; }

        /// <summary>
        /// ["<c>quote_currency</c>"] Quote Asset
        /// </summary>
        [JsonPropertyName("quote_currency")]
        public string QuoteAsset { get; set; } = string.Empty;

        /// <summary>
        /// ["<c>quote_currency_uuid</c>"] Quote Currency Uuid
        /// </summary>
        [JsonPropertyName("quote_currency_uuid")]
        public string? QuoteCurrencyUuid { get; set; }

        /// <summary>
        /// ["<c>settlement_currency</c>"] Settlement Asset
        /// </summary>
        [JsonPropertyName("settlement_currency")]
        public string? SettlementAsset { get; set; }

        /// <summary>
        /// ["<c>settlement_period</c>"] Settlement Period
        /// </summary>
        [JsonPropertyName("settlement_period")]
        public CoinbaseDerivativesSymbolSettlementPeriod? SettlementPeriod { get; set; }

        /// <summary>
        /// ["<c>state</c>"] State
        /// </summary>
        [JsonPropertyName("state")]
        public CoinbaseDerivativesTickerState? State { get; set; }

        /// <summary>
        /// ["<c>strike</c>"] Strike
        /// </summary>
        [JsonPropertyName("strike")]
        public decimal? Strike { get; set; }

        /// <summary>
        /// ["<c>taker_commission</c>"] Taker Commission
        /// </summary>
        [JsonPropertyName("taker_commission")]
        public decimal? TakerCommission { get; set; }

        /// <summary>
        /// ["<c>tick_size</c>"] Tick Size
        /// </summary>
        [JsonPropertyName("tick_size")]
        public decimal? TickSize { get; set; }

        /// <summary>
        /// ["<c>tick_size_steps</c>"] Tick Size Steps
        /// </summary>
        [JsonPropertyName("tick_size_steps")]
        public CoinbaseDerivativesTickSizeStep[]? TickSizeSteps { get; set; }

        /// <summary>
        /// ["<c>underlying_type</c>"] Underlying Type
        /// </summary>
        [JsonPropertyName("underlying_type")]
        public CoinbaseDerivativesSymbolUnderlyingType? UnderlyingType { get; set; }
    }
}
