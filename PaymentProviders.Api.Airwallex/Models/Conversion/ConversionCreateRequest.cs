using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class ConversionCreateRequest
{
    /// <summary>The application fee options applied to the transaction.</summary>
    [JsonProperty("application_fee_options")]
    public List<ConversionCreateRequestApplicationFeeOptionsItem>? ApplicationFeeOptions { get; set; }

    /// <summary>Amount in <c>buy_currency</c> that the client buys. Must be specified if <c>sell_amount</c> is not specified.</summary>
    [JsonProperty("buy_amount")]
    public string? BuyAmount { get; set; }

    /// <summary>Currency that the client buys (in 3-letter ISO-4217 format).</summary>
    /// <seealso cref="AirwallexCurrencies"/>
    [JsonProperty("buy_currency")]
    public string? BuyCurrency { get; set; }

    /// <summary>Date on which the conversion will be settled. <c>conversion_date</c> defaults to current date, if funding is available, unless specified.</summary>
    [JsonProperty("conversion_date")]
    public string? ConversionDate { get; set; }

    /// <summary>The funding information for this conversion. By default (when the funding object is not specified), conversions will source funds from the wallet.</summary>
    [JsonProperty("funding_source")]
    public ConversionCreateRequestFundingSource? FundingSource { get; set; }

    /// <summary>A set of key-value pairs for storing your own data together with the conversion.</summary>
    [JsonProperty("metadata")]
    public Dictionary<string, string>? Metadata { get; set; }

    /// <summary>Provide a valid Quote unique identifier if you want the conversion executed at the <c>client_rate</c> returned in the quote.</summary>
    [JsonProperty("quote_id")]
    public string? QuoteId { get; set; }

    /// <summary>Client-generated idempotency key. Must be unique per request attempt. Conversion requests with the same <c>request_id</c> will be rejected. Parameter supports a maximum of 64 characters.</summary>
    [JsonProperty("request_id")]
    public string? RequestId { get; set; }

    /// <summary>Amount in <c>sell_currency</c> that the client sells. Must be specified if <c>buy_amount</c> is not specified.</summary>
    [JsonProperty("sell_amount")]
    public string? SellAmount { get; set; }

    /// <summary>Currency that the client sells (in 3-letter ISO-4217 format).</summary>
    /// <seealso cref="AirwallexCurrencies"/>
    [JsonProperty("sell_currency")]
    public string? SellCurrency { get; set; }
}
