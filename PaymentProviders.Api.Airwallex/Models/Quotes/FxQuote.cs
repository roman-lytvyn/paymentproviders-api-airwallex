using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class FxQuote
{
    /// <summary>Application fees in this transaction.</summary>
    [JsonProperty("application_fees")]
    public List<ApplicationFee>? ApplicationFees { get; set; }

    /// <summary>For reference purposes only. This is a reference rate Airwallex compiles by analyzing prices across multiple banking providers and independent rate publishers.</summary>
    [JsonProperty("awx_rate")]
    public decimal? AwxRate { get; set; }

    /// <summary><c>buy_amount</c> copied from the Quote request (if specified). Otherwise, this is calculated by multiplying/dividing the <c>sell_amount</c> by the FX quote depending on the direction of the currency pair.</summary>
    [JsonProperty("buy_amount")]
    public decimal? BuyAmount { get; set; }

    /// <summary>Buy currency of the quote (3-letter ISO-4217 code).</summary>
    /// <seealso cref="AirwallexCurrencies"/>
    [JsonProperty("buy_currency")]
    public string? BuyCurrency { get; set; }

    /// <summary>The returned quote.</summary>
    [JsonProperty("client_rate")]
    public decimal? ClientRate { get; set; }

    /// <summary>Date on which the conversion will be settled. <c>conversion_date</c> defaults to current date, if funding is available, unless specified.</summary>
    [JsonProperty("conversion_date")]
    public string? ConversionDate { get; set; }

    /// <summary>The currency pair that the quote is for. The direction of the currency pair is per market convention where possible.</summary>
    [JsonProperty("currency_pair")]
    public string? CurrencyPair { get; set; }

    /// <summary>The currency where the client provided the exact amount for in the request.</summary>
    /// <seealso cref="AirwallexCurrencies"/>
    [JsonProperty("dealt_currency")]
    public string? DealtCurrency { get; set; }

    /// <summary>For reference purposes only. This rate represents the midpoint of the current bid and ask price.</summary>
    [JsonProperty("mid_rate")]
    public decimal? MidRate { get; set; }

    /// <summary>The quote unique identifier.</summary>
    [JsonProperty("quote_id")]
    public string? QuoteId { get; set; }

    /// <summary>Breakdown of rates at different user levels.</summary>
    [JsonProperty("rate_details")]
    public List<RateDetail>? RateDetails { get; set; }

    /// <summary><c>sell_amount</c> copied from the Quote request (if specified). Otherwise, this is calculated by multiplying/dividing the <c>buy_amount</c> by the FX quote depending on the direction of the currency pair.</summary>
    [JsonProperty("sell_amount")]
    public decimal? SellAmount { get; set; }

    /// <summary>Sell currency of the quote (3-letter ISO-4217 code).</summary>
    /// <seealso cref="AirwallexCurrencies"/>
    [JsonProperty("sell_currency")]
    public string? SellCurrency { get; set; }

    /// <summary>Quote usage.</summary>
    /// <seealso cref="FxQuoteUsage"/>
    [JsonProperty("usage")]
    public string? Usage { get; set; }

    /// <summary>Quote valid from in ISO8601 format (inclusive).</summary>
    [JsonProperty("valid_from_at")]
    public string? ValidFromAt { get; set; }

    /// <summary>Quote valid to in ISO8601 format (inclusive).</summary>
    [JsonProperty("valid_to_at")]
    public string? ValidToAt { get; set; }

    /// <summary>Quote validity period in the create request.</summary>
    /// <seealso cref="Validity"/>
    [JsonProperty("validity")]
    public string? Validity { get; set; }
}
