using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class PaymentIntentsCancelRequest
{
    /// <summary>The reason for canceling the Payment Intent.</summary>
    [JsonProperty("cancellation_reason")]
    public string? CancellationReason { get; set; }

    /// <summary>Unique request identifier specified by the merchant. Maximum length is 64.</summary>
    [JsonProperty("request_id")]
    public string? RequestId { get; set; }
}
