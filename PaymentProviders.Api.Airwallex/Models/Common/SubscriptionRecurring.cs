using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>The billing cycle for recurring charges.</summary>
public class SubscriptionRecurring
{
    /// <summary>The number of period units between subscription billing cycles. For example, the billing cycle is bi-monthly if <c>period=2</c> and <c>period_unit=MONTH</c>.</summary>
    [JsonProperty("period")]
    public long? Period { get; set; }

    /// <summary>Specifies billing frequency. One of <c>DAY</c>, <c>WEEK</c>, <c>MONTH</c> or <c>YEAR</c>.</summary>
    [JsonProperty("period_unit")]
    public string? PeriodUnit { get; set; }
}
