using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class HostedFlowsAuthorizeRequest
{
    /// <summary>The platform’s identifier for the user, such as a user unique identifier, session unique identifier, or access token.</summary>
    [JsonProperty("identity")]
    public string? Identity { get; set; }
}
