using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>The defense information when a Payment Dispute is raised due to a duplicate charge.</summary>
public class PaymentDisputesChallengeRequestDuplicateChargeInfo
{
    /// <summary>The explanation of duplicate payment.</summary>
    [JsonProperty("explanation")]
    public string? Explanation { get; set; }

    /// <summary>The unique identifier of duplicate payment.</summary>
    [JsonProperty("payment_id")]
    public string? PaymentId { get; set; }
}
