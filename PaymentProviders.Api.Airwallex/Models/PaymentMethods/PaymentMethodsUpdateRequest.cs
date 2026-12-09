using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class PaymentMethodsUpdateRequest
{
    /// <summary>Card information. This must be provided.</summary>
    [JsonProperty("card")]
    public PaymentMethodsUpdateRequestCard? Card { get; set; }

    /// <summary>Unique request identifier specified by the merchant.</summary>
    [JsonProperty("request_id")]
    public string? RequestId { get; set; }
}
