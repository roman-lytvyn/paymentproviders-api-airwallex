using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary><c>DELAYED</c> reserve plan.</summary>
public class DelayedPlan
{
    /// <summary>the number of days that transaction amount will be held in your reserve account before they are released.</summary>
    [JsonProperty("delay_in_days")]
    public long? DelayInDays { get; set; }
}
