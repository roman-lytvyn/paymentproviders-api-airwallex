using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>The schedule for recurring transaction cycles. If no schedule is provided, the number of transactions allowed will be unlimited.</summary>
public class LinkedAccountsUpdateMandateRequestControlsSchedule
{
    /// <summary>The number of period units between recurring transaction cycles. For example, the transaction cycle is every quarter if period = 3 and period_unit = MONTH.</summary>
    [JsonProperty("period")]
    public long? Period { get; set; }

    /// <summary>Specifies transaction frequency.</summary>
    /// <seealso cref="PeriodUnit"/>
    [JsonProperty("period_unit")]
    public string? PeriodUnit { get; set; }
}
