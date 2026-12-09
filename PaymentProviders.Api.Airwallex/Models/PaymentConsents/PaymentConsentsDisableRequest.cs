using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class PaymentConsentsDisableRequest
{
    /// <summary>Unique request identifier specified by the merchant. Maximum length is 64.</summary>
    [JsonProperty("request_id")]
    public string? RequestId { get; set; }
}
