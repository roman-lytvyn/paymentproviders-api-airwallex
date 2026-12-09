using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Deposit fee.</summary>
public class DepositFee
{
    /// <summary>Fee amount of this deposit.</summary>
    [JsonProperty("amount")]
    public decimal? Amount { get; set; }

    /// <summary>Fee <c>currency</c> (3-letter ISO-4217 code) of this deposit.</summary>
    /// <seealso cref="AirwallexCurrencies"/>
    [JsonProperty("currency")]
    public string? Currency { get; set; }
}
