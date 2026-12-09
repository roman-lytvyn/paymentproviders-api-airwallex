using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class PaymentDisputesAcceptRequest
{
    /// <summary>User unique identifier of person/system accepts Payment Dispute.</summary>
    [JsonProperty("accepted_by")]
    public string? AcceptedBy { get; set; }

    /// <summary>The accept description.</summary>
    [JsonProperty("description")]
    public string? Description { get; set; }

    /// <summary>The accept reason, <c>OTHERS</c> is used by default. One of - <c>AGREEMENT_REACHED_WITH_CUSTOMER</c> - <c>CUSTOMER_RELATIONSHIP_MAINTENANCE</c> - <c>LOW_VALUE_TRANSACTION</c> - <c>VALID_CUSTOMER_DISPUTE</c> - <c>COLLABORATION_ACCEPTED_MANUAL</c> - <c>OTHERS</c>.</summary>
    [JsonProperty("reason")]
    public string? Reason { get; set; }

    /// <summary>The Refund to be created. It is applicable when accepting a dispute at the <c>RFI</c> stage.</summary>
    [JsonProperty("refund")]
    public PaymentDisputesAcceptRequestRefund? Refund { get; set; }

    /// <summary>Unique request identifier specified by the merchant.</summary>
    [JsonProperty("request_id")]
    public string? RequestId { get; set; }
}
