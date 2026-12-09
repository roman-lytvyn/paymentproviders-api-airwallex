using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class AcceptDetails
{
    /// <summary>The time when the user accepted the Payment Dispute.</summary>
    [JsonProperty("accepted_at")]
    public string? AcceptedAt { get; set; }

    /// <summary>User unique identifier of person/system actioned on case.</summary>
    [JsonProperty("accepted_by")]
    public string? AcceptedBy { get; set; }

    /// <summary>The accept description.</summary>
    [JsonProperty("description")]
    public string? Description { get; set; }

    /// <summary>The accept reason. One of - <c>AGREEMENT_REACHED_WITH_CUSTOMER</c> - <c>CUSTOMER_RELATIONSHIP_MAINTENANCE</c> - <c>LOW_VALUE_TRANSACTION</c> - <c>VALID_CUSTOMER_DISPUTE</c> - <c>NO_ACTION_TAKEN_BY_MERCHANT</c> - <c>RDR_AUTO_ACCEPTED</c> - <c>COLLABORATION_ACCEPTED_MANUAL</c> - <c>COLLABORATION_AUTO_ACCEPTED</c> - <c>COLLABORATION_AUTO_ACCEPTED_BY_EXPIRY</c> - <c>OTHERS</c>.</summary>
    [JsonProperty("reason")]
    public string? Reason { get; set; }

    /// <summary>The Refund requested to be created.</summary>
    [JsonProperty("refund")]
    public RefundRequest? Refund { get; set; }

    /// <summary>The stage when dispute is accepted. Possible values: <c>RFI</c>, <c>PRE_CHARGEBACK</c>, <c>CHARGEBACK</c>, <c>PRE_ARBITRATION</c>.</summary>
    [JsonProperty("stage")]
    public string? Stage { get; set; }
}
