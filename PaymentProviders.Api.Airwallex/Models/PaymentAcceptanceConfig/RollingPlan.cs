using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary><c>ROLLING</c> reserve plan.</summary>
public class RollingPlan
{
    /// <summary>the percentage of the transaction amount that will be held in the reserve account.</summary>
    [JsonProperty("rolling_percentage")]
    public decimal? RollingPercentage { get; set; }

    /// <summary>the number of days that the reserved funds will be held before they are released.</summary>
    [JsonProperty("rolling_window_in_days")]
    public long? RollingWindowInDays { get; set; }
}
