using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Agreement to terms and conditions required, only if account is submitted without having agreed.</summary>
public class SimulationAgreementToTermsAndConditionsRequired
{
    /// <summary>Call this endpoint to agree to terms and conditions.</summary>
    [JsonProperty("endpoint")]
    public string? Endpoint { get; set; }

    /// <summary>Message describing what needs to be done to agree to terms and conditions.</summary>
    [JsonProperty("message")]
    public string? Message { get; set; }

    /// <summary>Call the endpoint with this http method to agree to terms and conditions.</summary>
    [JsonProperty("method")]
    public string? Method { get; set; }
}
