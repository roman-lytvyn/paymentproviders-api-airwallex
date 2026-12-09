using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>For a specific local clearing system, this serves as the unique alternate identifier for a global account. For CAD Global Accounts: Re-submitting the same email address (alternate_account_identifiers.value from GET /api/v1/global_accounts/{id}) will resend the Autodeposit confirmation email.</summary>
public class GlobalAccountsUpdateRequestAlternateAccountIdentifiers
{
    /// <summary>Applicable only for CA Global Accounts. Supported Formats.</summary>
    [JsonProperty("email")]
    public string? Email { get; set; }
}
