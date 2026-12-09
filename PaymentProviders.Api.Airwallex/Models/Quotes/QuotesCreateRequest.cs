using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class QuotesCreateRequest
{
    /// <summary>The application fee options applied to the transaction.</summary>
    [JsonProperty("application_fee_options")]
    public List<QuotesCreateRequestApplicationFeeOptionsItem>? ApplicationFeeOptions { get; set; }

    /// <summary>Amount the client buys in <c>buy_currency</c> (must be blank if <c>sell_amount</c> is specified).</summary>
    [JsonProperty("buy_amount")]
    public decimal? BuyAmount { get; set; }

    /// <summary>Currency (3-letter ISO-4217 code) the client buys.</summary>
    /// <seealso cref="AirwallexCurrencies"/>
    [JsonProperty("buy_currency")]
    public string? BuyCurrency { get; set; }

    /// <summary>Date on which the conversion will be settled. <c>conversion_date</c> defaults to current date, if funding is available, unless specified.</summary>
    [JsonProperty("conversion_date")]
    public string? ConversionDate { get; set; }

    /// <summary>Amount the client sells in <c>sell_currency</c> (must be blank if <c>buy_amount</c> is specified).</summary>
    [JsonProperty("sell_amount")]
    public decimal? SellAmount { get; set; }

    /// <summary>Currency (3-letter ISO-4217 code) the client sells. This is the currency you will need to send us by the settlement cutoff time.</summary>
    /// <seealso cref="AirwallexCurrencies"/>
    [JsonProperty("sell_currency")]
    public string? SellCurrency { get; set; }

    /// <summary>Quote validity period.</summary>
    /// <seealso cref="Validity"/>
    [JsonProperty("validity")]
    public string? Validity { get; set; }
}
