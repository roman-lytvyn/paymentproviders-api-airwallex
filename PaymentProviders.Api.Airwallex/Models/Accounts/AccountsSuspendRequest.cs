using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class AccountsSuspendRequest
{
    /// <summary>The reason for the account suspension.</summary>
    [JsonProperty("message")]
    public string? Message { get; set; }
}
