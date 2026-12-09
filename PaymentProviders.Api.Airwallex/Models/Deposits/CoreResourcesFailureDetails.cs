using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Empty unless the deposit is in a failure status (<c>REJECTED</c>, <c>REVERSED</c>).</summary>
public class CoreResourcesFailureDetails
{
    /// <summary>Error code (details can be found here).</summary>
    [JsonProperty("code")]
    public string? Code { get; set; }

    /// <summary>Error code ISO 20022 (details can be found here).</summary>
    [JsonProperty("iso_code")]
    public string? IsoCode { get; set; }

    /// <summary>A set of original information received from the local clearing system.</summary>
    [JsonProperty("provider_failure_details")]
    public ProviderFailureDetails? ProviderFailureDetails { get; set; }
}
