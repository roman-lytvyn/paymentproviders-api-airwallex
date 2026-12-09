using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Details about why the funding has failed. Only present when the funding is in a failure state.</summary>
public class SimulationFailureDetails
{
    /// <summary>Error code (details can be found here).</summary>
    [JsonProperty("code")]
    public string? Code { get; set; }

    /// <summary>Error code ISO 20022 (details can be found here).</summary>
    [JsonProperty("iso_code")]
    public string? IsoCode { get; set; }

    /// <summary>A set of original information received from the local clearing system.</summary>
    [JsonProperty("provider_failure_details")]
    public SimulationProviderFailureDetails? ProviderFailureDetails { get; set; }
}
