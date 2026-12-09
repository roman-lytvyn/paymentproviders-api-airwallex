using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class WebhooksUpdateRequest
{
    /// <summary>The endpoint where events are sent to.</summary>
    [JsonProperty("url")]
    public string? Url { get; set; }
}
