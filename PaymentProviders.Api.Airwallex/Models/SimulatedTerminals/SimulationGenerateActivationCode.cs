using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class SimulationGenerateActivationCode
{
    /// <summary>The activation code read from the terminal.</summary>
    [JsonProperty("activation_code")]
    public string? ActivationCode { get; set; }

    /// <summary>Expiration time of the activation code.</summary>
    [JsonProperty("expires_at")]
    public long? ExpiresAt { get; set; }
}
