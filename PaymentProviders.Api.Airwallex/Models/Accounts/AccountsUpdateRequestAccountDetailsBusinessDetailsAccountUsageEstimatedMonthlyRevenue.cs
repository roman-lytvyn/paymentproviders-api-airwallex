using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>The approximate amount of revenue a business generates in a month.</summary>
public class AccountsUpdateRequestAccountDetailsBusinessDetailsAccountUsageEstimatedMonthlyRevenue
{
    /// <summary>The approximate amount of revenue a business generates in a month.</summary>
    [JsonProperty("amount")]
    public string? Amount { get; set; }

    /// <summary>Currency of the revenue. (3-letter ISO 4217 currency code).</summary>
    /// <seealso cref="AirwallexCurrencies"/>
    [JsonProperty("currency")]
    public string? Currency { get; set; }
}
