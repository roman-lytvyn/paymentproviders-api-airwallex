using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>The duration of the coupon to apply, when <c>duration_type</c>is <c>CUSTOM</c>. <c>null</c> if <c>duration_type</c> is <c>ONCE</c> or <c>INDEFINITELY</c>. This field cannot be updated once the coupon has been redeemed.</summary>
public class CouponsUpdateRequestDuration
{
    /// <summary>The number of <c>period_unit</c>.</summary>
    [JsonProperty("period")]
    public long? Period { get; set; }

    /// <summary>Specifies duration. One of <c>DAY</c>, <c>WEEK</c>, <c>MONTH</c>, <c>YEAR</c>.</summary>
    [JsonProperty("period_unit")]
    public string? PeriodUnit { get; set; }
}
