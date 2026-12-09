using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Contact information for the primary contact of the Airwallex specified account.</summary>
public class AccountsCreateAmendmentRequestPrimaryContact
{
    /// <summary>A valid email address.</summary>
    [JsonProperty("email")]
    public string? Email { get; set; }

    /// <summary>A valid mobile phone number.</summary>
    [JsonProperty("mobile")]
    public string? Mobile { get; set; }
}
