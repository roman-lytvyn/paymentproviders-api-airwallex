using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class SimulationPaymentScenario
{
    /// <summary>The description of the payment scenario.</summary>
    [JsonProperty("description")]
    public string? Description { get; set; }

    /// <summary>The name of the payment scenario.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }
}
