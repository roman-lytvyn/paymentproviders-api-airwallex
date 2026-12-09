using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class SimulatedTransfersTransitionRequest
{
    /// <summary>The type of failure to simulate.</summary>
    /// <seealso cref="SimulatedTransfersTransitionRequestFailureType"/>
    [JsonProperty("failure_type")]
    public string? FailureType { get; set; }

    /// <summary>The next status to transition to. Status can be OVERDUE, PROCESSING, SENT, PAID, FAILED, and CANCELLED.</summary>
    [JsonProperty("next_status")]
    public string? NextStatus { get; set; }
}
