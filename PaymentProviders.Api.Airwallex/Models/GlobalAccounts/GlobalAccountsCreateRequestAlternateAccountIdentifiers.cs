using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>For a specific local clearing system, this serves as the unique alternate identifier for a global account.</summary>
public class GlobalAccountsCreateRequestAlternateAccountIdentifiers
{
    /// <summary>Applicable only for CA Global Accounts. Supported Formats.</summary>
    [JsonProperty("email")]
    public string? Email { get; set; }
}
