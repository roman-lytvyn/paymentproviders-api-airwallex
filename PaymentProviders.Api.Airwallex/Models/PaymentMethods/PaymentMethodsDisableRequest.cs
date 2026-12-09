using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class PaymentMethodsDisableRequest
{
    /// <summary>Unique request identifier specified by the merchant.</summary>
    [JsonProperty("request_id")]
    public string? RequestId { get; set; }
}
