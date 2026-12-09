using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class SimulatedTerminalsGeneerateActivationCodeRequest
{
    /// <summary>UUID of the request.</summary>
    [JsonProperty("request_id")]
    public string? RequestId { get; set; }
}
