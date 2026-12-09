using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Information for <c>PERSON</c> source.</summary>
public class SimulationRfiRequestItemSourcePerson
{
    /// <summary>First name of the person.</summary>
    [JsonProperty("first_name")]
    public string? FirstName { get; set; }

    /// <summary>Last name of the person.</summary>
    [JsonProperty("last_name")]
    public string? LastName { get; set; }
}
