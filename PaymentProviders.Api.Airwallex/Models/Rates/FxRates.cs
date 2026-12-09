using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class FxRates
{
    /// <summary>Buy currency of the rate (3-letter ISO-4217 code).</summary>
    /// <seealso cref="AirwallexCurrencies"/>
    [JsonProperty("buy_currency")]
    public string? BuyCurrency { get; set; }

    /// <summary>Date on which the conversion will be settled. <c>conversion_date</c> defaults to current date, if funding is available, unless specified.</summary>
    [JsonProperty("conversion_date")]
    public string? ConversionDate { get; set; }

    /// <summary>The time at which the request was made. Follows the same timestamp format as the rest of Airwallex’s APIs.</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>The currency pair that the rate is for. The direction of the currency pair is per market convention where possible.</summary>
    [JsonProperty("currency_pair")]
    public string? CurrencyPair { get; set; }

    /// <summary>The currency where the client provided the exact amount for in the request.</summary>
    /// <seealso cref="AirwallexCurrencies"/>
    [JsonProperty("dealt_currency")]
    public string? DealtCurrency { get; set; }

    /// <summary><c>sell_amount</c> copied from the Rate request (if specified). Otherwise, this is calculated by multiplying/dividing the <c>buy_amount</c> by the FX rate depending on the direction of the currency pair.</summary>
    [JsonProperty("rate")]
    public decimal? Rate { get; set; }

    /// <summary>Breakdown of rates at different user levels.</summary>
    [JsonProperty("rate_details")]
    public List<RateDetail>? RateDetails { get; set; }

    /// <summary>Sell currency of the rate (3-letter ISO-4217 code).</summary>
    /// <seealso cref="AirwallexCurrencies"/>
    [JsonProperty("sell_currency")]
    public string? SellCurrency { get; set; }
}
