using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class AccountsReactivateRequest
{
    /// <summary>Provides the additional comment message for the account reactivation.</summary>
    [JsonProperty("message")]
    public string? Message { get; set; }
}
