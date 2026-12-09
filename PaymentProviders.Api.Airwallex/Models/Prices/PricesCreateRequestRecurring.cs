using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>The frequency at which the price is charged. null for one-time charge.</summary>
public class PricesCreateRequestRecurring
{
    /// <summary>The number of period units between subscription billing cycles. For example, the billing cycle is bi-monthly if <c>period=2</c> and <c>period_unit=MONTH</c>. Defaults to <c>1</c>.</summary>
    [JsonProperty("period")]
    public long? Period { get; set; }

    /// <summary>Specifies billing frequency. One of <c>DAY</c>, <c>WEEK</c>, <c>MONTH</c> or <c>YEAR</c>.</summary>
    [JsonProperty("period_unit")]
    public string? PeriodUnit { get; set; }
}
