using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>The description of the question.</summary>
public class SimulationRfiRequestItemContent
{
    /// <summary>Content in English.</summary>
    [JsonProperty("en")]
    public string? En { get; set; }

    /// <summary>Content in Chinese.</summary>
    [JsonProperty("zh")]
    public string? Zh { get; set; }
}
