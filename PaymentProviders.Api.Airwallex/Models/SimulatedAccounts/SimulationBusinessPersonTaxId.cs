using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Tax unique identifier.</summary>
public class SimulationBusinessPersonTaxId
{
    /// <summary>Tax unique identifier number.</summary>
    [JsonProperty("number")]
    public string? Number { get; set; }

    /// <summary>Tax unique identifier type.</summary>
    /// <seealso cref="SimulationBusinessPersonTaxIdType"/>
    [JsonProperty("type")]
    public string? Type { get; set; }
}
