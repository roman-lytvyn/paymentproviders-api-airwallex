using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Required information to verify a Linked Account with Plaid authentication, which could be parsed from the Plaid Modal onSuccess callback.</summary>
public class LinkedAccountsCreateRequestPlaid
{
    /// <summary>The bank account that was selected in the Plaid Modal.</summary>
    [JsonProperty("account")]
    public LinkedAccountsCreateRequestPlaidAccount? Account { get; set; }

    /// <summary>The financial institution that was selected in the Plaid Modal.</summary>
    [JsonProperty("institution")]
    public LinkedAccountsCreateRequestPlaidInstitution? Institution { get; set; }

    /// <summary>The Plaid Public Token.</summary>
    [JsonProperty("public_token")]
    public string? PublicToken { get; set; }
}
