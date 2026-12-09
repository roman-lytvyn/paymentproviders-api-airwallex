using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class SimulationSandboxOnlyOffboarding
{
    /// <summary>Additional notes or comments regarding the offboarding.</summary>
    [JsonProperty("comment")]
    public string? Comment { get; set; }

    /// <summary>The time when the offboarding request was created.</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>Unique ID for the offboarding.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>Reasons for the account offboarding provided by the customer.</summary>
    [JsonProperty("reason_code")]
    public string? ReasonCode { get; set; }

    /// <summary>Offboarding status.</summary>
    /// <seealso cref="SimulationSandboxOnlyOffboardingStatus"/>
    [JsonProperty("status")]
    public string? Status { get; set; }

    /// <summary>The time when the offboarding request was last updated.</summary>
    [JsonProperty("updated_at")]
    public string? UpdatedAt { get; set; }
}
