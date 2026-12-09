using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>The reactivate details for ACTIVE account with reactivation history.</summary>
public class SimulationReactivateDetail
{
    [JsonProperty("message")]
    public string? Message { get; set; }

    [JsonProperty("reactivated_at")]
    public string? ReactivatedAt { get; set; }
}
