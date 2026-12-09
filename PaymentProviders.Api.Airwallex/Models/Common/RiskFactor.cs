using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class RiskFactor
{
    /// <summary>Risk factor description.</summary>
    [JsonProperty("description")]
    public string? Description { get; set; }
}
