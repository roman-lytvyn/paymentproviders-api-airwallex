using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class FraudFeedbackIssuingRequest
{
    /// <summary>Unique id for the authorization.</summary>
    [JsonProperty("authorization_id")]
    public string? AuthorizationId { get; set; }

    /// <summary>The cardholder authorization status. Use <c>AUTHORIZED_BY_CARDHOLDER</c>, <c>NOT_AUTHORIZED_BY_CARDHOLDER</c>.</summary>
    [JsonProperty("cardholder_decision")]
    public string? CardholderDecision { get; set; }
}
