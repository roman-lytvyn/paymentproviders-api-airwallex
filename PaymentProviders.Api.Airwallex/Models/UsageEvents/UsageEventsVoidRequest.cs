using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class UsageEventsVoidRequest
{
    /// <summary>Unique identifier of a previous event.</summary>
    [JsonProperty("merchant_event_id")]
    public string? MerchantEventId { get; set; }
}
