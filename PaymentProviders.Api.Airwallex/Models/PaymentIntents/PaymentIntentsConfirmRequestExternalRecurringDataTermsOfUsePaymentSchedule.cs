using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class PaymentIntentsConfirmRequestExternalRecurringDataTermsOfUsePaymentSchedule
{
    /// <summary>The number of period units between billing cycles. For example, the payment cycle is one month if period=1 and period_unit=MONTH. Required when merchant_trigger_reason = scheduled.</summary>
    [JsonProperty("period")]
    public long? Period { get; set; }

    /// <summary>Specifies billing frequency. One of <c>DAY</c>, <c>WEEK</c>, <c>MONTH</c>, and <c>YEAR</c>. Required when merchant_trigger_reason = scheduled.</summary>
    [JsonProperty("period_unit")]
    public string? PeriodUnit { get; set; }
}
