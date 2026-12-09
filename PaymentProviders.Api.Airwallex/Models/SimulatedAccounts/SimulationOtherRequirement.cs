using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class SimulationOtherRequirement
{
    /// <summary>Error code for what caused this requirement.</summary>
    [JsonProperty("error_code")]
    public string? ErrorCode { get; set; }

    /// <summary>Information on requirement.</summary>
    [JsonProperty("message")]
    public string? Message { get; set; }
}
