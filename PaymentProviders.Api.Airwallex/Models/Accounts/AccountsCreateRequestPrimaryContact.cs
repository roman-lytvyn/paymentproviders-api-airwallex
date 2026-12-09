using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Contact information for the the primary contact of the Airwallex specified account. It is required to provide at least one form of contact information.</summary>
public class AccountsCreateRequestPrimaryContact
{
    /// <summary>A valid email address.</summary>
    [JsonProperty("email")]
    public string? Email { get; set; }

    /// <summary>A valid mobile phone number.</summary>
    [JsonProperty("mobile")]
    public string? Mobile { get; set; }
}
