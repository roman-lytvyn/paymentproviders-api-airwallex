using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class GlobalAccountsUpdateRequest
{
    /// <summary>For a specific local clearing system, this serves as the unique alternate identifier for a global account. For CAD Global Accounts: Re-submitting the same email address (alternate_account_identifiers.value from GET /api/v1/global_accounts/{id}) will resend the Autodeposit confirmation email.</summary>
    [JsonProperty("alternate_account_identifiers")]
    public GlobalAccountsUpdateRequestAlternateAccountIdentifiers? AlternateAccountIdentifiers { get; set; }

    /// <summary>Target currency that incoming funds will be converted to. Applicable only when Global Account country is ID. Supported currencies (3-letter ISO-4217 code).</summary>
    /// <seealso cref="AirwallexCurrencies"/>
    [JsonProperty("deposit_conversion_currency")]
    public string? DepositConversionCurrency { get; set; }

    /// <summary>Nickname of the global account.</summary>
    [JsonProperty("nick_name")]
    public string? NickName { get; set; }
}
