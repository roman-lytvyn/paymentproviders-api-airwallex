using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Information about AI dispute automation, including recommendation and current status. Applicable only when the stage is <c>CHARGEBACK</c>.</summary>
public class AiDisputeAutomation
{
    /// <summary>The AI recommendation for the dispute, present when status is <c>AVAILABLE</c>.</summary>
    [JsonProperty("recommendation")]
    public AiDisputeRecommendation? Recommendation { get; set; }

    /// <summary>Indicates whether AI Dispute Automation is available. Possible values: <c>AVAILABLE</c>, <c>UNAVAILABLE</c>.</summary>
    [JsonProperty("status")]
    public string? Status { get; set; }

    /// <summary>The reason AI Dispute Automation is unavailable. Possible values: - DISABLED: AI Dispute Automation is currently disabled. Activate it to use this feature. - NOT_SUPPORTED: AI Dispute Automation is not available for the current dispute.</summary>
    [JsonProperty("unavailable_reason")]
    public string? UnavailableReason { get; set; }
}
