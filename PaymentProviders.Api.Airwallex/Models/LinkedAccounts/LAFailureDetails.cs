using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Empty unless the Linked Account is in a failure status (<c>REQUIRES_ACTION</c>, <c>FAILED</c>).</summary>
public class LAFailureDetails
{
    /// <summary>Error code.</summary>
    [JsonProperty("code")]
    public string? Code { get; set; }

    /// <summary>Error code ISO 20022.</summary>
    [JsonProperty("iso_code")]
    public string? IsoCode { get; set; }

    /// <summary>A set of original information received from the local clearing system.</summary>
    [JsonProperty("provider_failure_details")]
    public LAProviderFailureDetails? ProviderFailureDetails { get; set; }
}
