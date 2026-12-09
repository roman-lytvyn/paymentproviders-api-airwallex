using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class LinkedAccountBalance
{
    /// <summary>Amount of your available balance.</summary>
    [JsonProperty("available_amount")]
    public decimal? AvailableAmount { get; set; }

    /// <summary>Currency of your available balance (3-letter ISO-4217 code).</summary>
    /// <seealso cref="AirwallexCurrencies"/>
    [JsonProperty("currency")]
    public string? Currency { get; set; }
}
