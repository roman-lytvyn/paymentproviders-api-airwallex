using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class SubscriptionsCancelRequest
{
    /// <summary>Determines how to handle prorations when canceling the Subscription. One of <c>ALL</c>, <c>PRORATED</c>, <c>NONE</c>. - <c>ALL</c>: refund the charge of the current period. - <c>PRORATED</c>: refund the proration. - <c>NONE</c>: won't refund for the Subscription's unused time.</summary>
    [JsonProperty("proration_behavior")]
    public string? ProrationBehavior { get; set; }

    /// <summary>Unique request ID specified by the merchant.</summary>
    [JsonProperty("request_id")]
    public string? RequestId { get; set; }
}
