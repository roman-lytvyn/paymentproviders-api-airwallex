using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class SimulatedAccountsUpdateStatusRequest
{
    /// <summary>Force the account to transition the status. This is true by default. If this is set to false, then any action_required state will not be cleared.</summary>
    [JsonProperty("force")]
    public bool? Force { get; set; }

    /// <summary>The connected account status to transition to.</summary>
    /// <seealso cref="SimulatedAccountsUpdateStatusRequestNextStatus"/>
    [JsonProperty("next_status")]
    public string? NextStatus { get; set; }
}
