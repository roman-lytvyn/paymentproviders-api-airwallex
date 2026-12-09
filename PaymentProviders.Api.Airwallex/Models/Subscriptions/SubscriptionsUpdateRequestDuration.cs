using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>The total billing duration of the subscription. The subscription will continue indefinitely if <c>duration</c>, <c>remaining_duration</c> and <c>ends_at</c> are all null in the update request.</summary>
public class SubscriptionsUpdateRequestDuration
{
    /// <summary>The number of period units.</summary>
    [JsonProperty("period")]
    public long? Period { get; set; }

    /// <summary>Specifies billing duration. One of <c>DAY</c>, <c>WEEK</c>, <c>MONTH</c> or <c>YEAR</c>.</summary>
    [JsonProperty("period_unit")]
    public string? PeriodUnit { get; set; }
}
