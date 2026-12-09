using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary><c>DELAYED_ROLLING</c> reserve plan.</summary>
public class DelayedRollingPlan
{
    /// <summary>the number of days that transaction amount will be held in your reserve account after transaction.</summary>
    [JsonProperty("delay_in_days")]
    public long? DelayInDays { get; set; }

    /// <summary>the percentage of the transaction amount that will be held in the reserve account after <c>delay_in_days</c>.</summary>
    [JsonProperty("rolling_percentage")]
    public decimal? RollingPercentage { get; set; }

    /// <summary>the number of days that the reserved funds will be held in the reserve account after <c>delay_in_days</c>.</summary>
    [JsonProperty("rolling_window_in_days")]
    public long? RollingWindowInDays { get; set; }
}
