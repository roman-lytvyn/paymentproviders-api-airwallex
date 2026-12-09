using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>The DCC data that can be used to complete this action.</summary>
public class DccData
{
    /// <summary>The proposed payment amount after Dynamic Currency Conversion (DCC).</summary>
    [JsonProperty("amount")]
    public decimal? Amount { get; set; }

    /// <summary>The proposed client rate for DCC.</summary>
    [JsonProperty("client_rate")]
    public decimal? ClientRate { get; set; }

    /// <summary>Three-letter ISO code of the payment currency after DCC.</summary>
    /// <seealso cref="AirwallexCurrencies"/>
    [JsonProperty("currency")]
    public string? Currency { get; set; }

    /// <summary>Six-letter code representing the pair of Payment Intent currency and the proposed payment currency after DCC. Notice the preceding currency does not always represent the Payment Intent currency. The order of currencies only indicates the exchanging direction of <c>client_rate</c>.</summary>
    [JsonProperty("currency_pair")]
    public string? CurrencyPair { get; set; }

    /// <summary>Time at which the proposed <c>client_rate</c> expires.</summary>
    [JsonProperty("rate_expiry")]
    public string? RateExpiry { get; set; }

    /// <summary>Time at which the proposed <c>client_rate</c> was generated.</summary>
    [JsonProperty("rate_timestamp")]
    public string? RateTimestamp { get; set; }
}
