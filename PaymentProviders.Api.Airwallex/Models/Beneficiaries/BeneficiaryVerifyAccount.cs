using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Detailed verification results including name match results if available.</summary>
public class BeneficiaryVerifyAccount
{
    /// <summary>The result of account name check based on the <c>account_name</c> provided. See details in Product Docs.</summary>
    [JsonProperty("account_name_match_result")]
    public string? AccountNameMatchResult { get; set; }

    /// <summary>The account holder's name of the account specified if available.</summary>
    [JsonProperty("resolved_account_name")]
    public string? ResolvedAccountName { get; set; }

    /// <summary>Name of the account-holding bank if available.</summary>
    [JsonProperty("resolved_bank_name")]
    public string? ResolvedBankName { get; set; }
}
