using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class ReservePlan
{
    /// <summary><c>DELAYED</c> reserve plan.</summary>
    [JsonProperty("delayed")]
    public DelayedPlan? Delayed { get; set; }

    /// <summary><c>DELAYED_ROLLING</c> reserve plan.</summary>
    [JsonProperty("delayed_rolling")]
    public DelayedRollingPlan? DelayedRolling { get; set; }

    /// <summary><c>ROLLING</c> reserve plan.</summary>
    [JsonProperty("rolling")]
    public RollingPlan? Rolling { get; set; }

    /// <summary>The type of the reserve plan. Possible values: - <c>DELAYED</c>: All funds will settle to your wallet <c>delayed.delay_in_days</c> days after transaction. - <c>ROLLING</c>: <c>rolling.rolling_percentage</c> percent of funds will be held for <c>rolling.rolling_window_in_days</c> days, while the rest will settle in 2-3 days after transaction. - <c>DELAYED_ROLLING</c>: Combination of <c>DELAYED</c> and <c>ROLLING</c> reserve plans. All funds will be held for <c>delayed_rolling.delay_in_days</c> days and <c>delayed_rolling.rolling_percentage</c> percent of funds will be held for additional <c>delayed_rolling.rolling_window_in_days</c> after transaction.</summary>
    [JsonProperty("type")]
    public string? Type { get; set; }
}
