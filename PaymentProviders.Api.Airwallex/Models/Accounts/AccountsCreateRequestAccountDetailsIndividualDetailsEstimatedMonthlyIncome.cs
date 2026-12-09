using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Estimate of monthly income.</summary>
public class AccountsCreateRequestAccountDetailsIndividualDetailsEstimatedMonthlyIncome
{
    /// <summary>Estimate of monthly income.</summary>
    [JsonProperty("amount")]
    public string? Amount { get; set; }

    /// <summary>Currency of the income. (3-letter ISO 4217 currency code).</summary>
    /// <seealso cref="AirwallexCurrencies"/>
    [JsonProperty("currency")]
    public string? Currency { get; set; }
}
