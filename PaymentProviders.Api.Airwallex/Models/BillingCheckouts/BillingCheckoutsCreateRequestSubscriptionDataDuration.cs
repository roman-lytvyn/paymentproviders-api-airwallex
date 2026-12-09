using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>The total duration of the subscription.</summary>
public class BillingCheckoutsCreateRequestSubscriptionDataDuration
{
    /// <summary>The number of period units.</summary>
    [JsonProperty("period")]
    public long? Period { get; set; }

    /// <summary>Specifies billing duration. One of <c>DAY</c>, <c>WEEK</c>, <c>MONTH</c> or <c>YEAR</c>.</summary>
    [JsonProperty("period_unit")]
    public string? PeriodUnit { get; set; }
}
