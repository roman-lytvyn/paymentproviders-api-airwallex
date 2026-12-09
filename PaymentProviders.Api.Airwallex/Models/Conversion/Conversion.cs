using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class Conversion
{
    /// <summary>The application fee options applied to the transaction.</summary>
    [JsonProperty("application_fee_options")]
    public List<ApplicationFeeOption>? ApplicationFeeOptions { get; set; }

    /// <summary>Application fees in this transaction.</summary>
    [JsonProperty("application_fees")]
    public List<ApplicationFee>? ApplicationFees { get; set; }

    /// <summary>For reference purposes only. This is a reference rate Airwallex compiles by analyzing prices across multiple banking providers and independent rate publishers.</summary>
    [JsonProperty("awx_rate")]
    public decimal? AwxRate { get; set; }

    /// <summary>The amount in <c>buy_currency</c> that was bought by the client.</summary>
    [JsonProperty("buy_amount")]
    public decimal? BuyAmount { get; set; }

    /// <summary>Currency that the client bought (in 3-letter ISO-4217 format).</summary>
    /// <seealso cref="AirwallexCurrencies"/>
    [JsonProperty("buy_currency")]
    public string? BuyCurrency { get; set; }

    /// <summary>The transaction execution rate of the conversion. This is the rate at which the client is charged.</summary>
    [JsonProperty("client_rate")]
    public decimal? ClientRate { get; set; }

    /// <summary>Date on which the conversion will be settled. <c>conversion_date</c> defaults to current date, if funding is available, unless specified.</summary>
    [JsonProperty("conversion_date")]
    public string? ConversionDate { get; set; }

    /// <summary>Airwallex-generated unique identifier for the conversion record.</summary>
    [JsonProperty("conversion_id")]
    public string? ConversionId { get; set; }

    /// <summary>The time at which the conversion was created. Follows the same timestamp format as the rest of Airwallex’s APIs.</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>The currency pair associated with <c>awx_rate</c> and <c>client_rate</c>.</summary>
    [JsonProperty("currency_pair")]
    public string? CurrencyPair { get; set; }

    /// <summary>Dealt denotes the fixed side of the conversion request. If <c>buy_amount</c> was specified, then <c>buy_currency</c>; else, <c>sell_currency</c> (in 3-letter ISO-4217 format).</summary>
    /// <seealso cref="AirwallexCurrencies"/>
    [JsonProperty("dealt_currency")]
    public string? DealtCurrency { get; set; }

    /// <summary>The funding information for this conversion.</summary>
    [JsonProperty("funding")]
    public TransactionalFXFunding? Funding { get; set; }

    /// <summary>The funding information for this conversion.</summary>
    [JsonProperty("funding_source")]
    public FundingSource? FundingSource { get; set; }

    /// <summary>For reference purposes only. This rate represents the midpoint of the current bid and ask price.</summary>
    [JsonProperty("mid_rate")]
    public decimal? MidRate { get; set; }

    /// <summary>The Quote used to execute the conversion. Echoes the request’s Quote unique identifier, if provided.</summary>
    [JsonProperty("quote_id")]
    public string? QuoteId { get; set; }

    /// <summary>Breakdown of rates at different user levels.</summary>
    [JsonProperty("rate_details")]
    public List<RateDetail>? RateDetails { get; set; }

    /// <summary>Echoes request’s client-supplied request unique identifier (idempotency key).</summary>
    [JsonProperty("request_id")]
    public string? RequestId { get; set; }

    /// <summary>The amount in <c>sell_currency</c> that was sold by the client.</summary>
    [JsonProperty("sell_amount")]
    public decimal? SellAmount { get; set; }

    /// <summary>Currency that the client sold (in 3-letter ISO-4217 format).</summary>
    /// <seealso cref="AirwallexCurrencies"/>
    [JsonProperty("sell_currency")]
    public string? SellCurrency { get; set; }

    /// <summary>This is latest time by which the <c>sell_amount</c> in <c>sell_currency</c> needs to be available in Airwallex account balance for the conversion to be successfully settled.</summary>
    [JsonProperty("settlement_cutoff_at")]
    public string? SettlementCutoffAt { get; set; }

    /// <summary>Shortened transaction unique identifier for ease of use within Web GUI and with Airwallex support.</summary>
    [JsonProperty("short_reference_id")]
    public string? ShortReferenceId { get; set; }

    /// <summary>Status of the conversion. Can be one of <c>SCHEDULED</c>, <c>CANCELLED</c>, <c>OVERDUE</c>, <c>SETTLED</c>.</summary>
    [JsonProperty("status")]
    public string? Status { get; set; }

    /// <summary>The time at which the conversion was last updated (including status changes). Follows the same timestamp format as the rest of Airwallex’s APIs.</summary>
    [JsonProperty("updated_at")]
    public string? UpdatedAt { get; set; }
}
