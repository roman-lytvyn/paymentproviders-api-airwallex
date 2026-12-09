using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Estimate of expected monthly transaction volume.</summary>
public class AccountsUpdateRequestAccountDetailsIndividualDetailsAccountUsageExpectedMonthlyTransactionVolume
{
    /// <summary>Estimate of the expected amount of money to be collected or paid out each month, in US dollars.</summary>
    [JsonProperty("amount")]
    public string? Amount { get; set; }

    /// <summary>Currency of the revenue. (3-letter ISO 4217 currency code).</summary>
    /// <seealso cref="AirwallexCurrencies"/>
    [JsonProperty("currency")]
    public string? Currency { get; set; }
}
