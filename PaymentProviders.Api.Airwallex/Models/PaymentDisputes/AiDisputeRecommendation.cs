using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>The AI recommendation for the dispute, present when status is <c>AVAILABLE</c>.</summary>
public class AiDisputeRecommendation
{
    /// <summary>The recommended action. Possible values: <c>Challenge</c>, <c>Accept</c>.</summary>
    [JsonProperty("action")]
    public string? Action { get; set; }

    /// <summary>The evidence fields listed below are recommended for challenging this dispute. For field definitions and accepted values, refer to the <c>evidence</c> object in Challenge a Payment Dispute.</summary>
    [JsonProperty("evidence_to_submit")]
    public List<string>? EvidenceToSubmit { get; set; }
}
