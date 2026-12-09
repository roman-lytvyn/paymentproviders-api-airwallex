using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>The bank account that was selected in the Plaid Modal.</summary>
public class LinkedAccountsCreateRequestPlaidAccount
{
    /// <summary>Plaid’s unique identifier for the account.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>The last 2-4 alphanumeric characters of an account's official account number.</summary>
    [JsonProperty("mask")]
    public string? Mask { get; set; }

    /// <summary>The name of the account, either assigned by the user or by the financial institution itself.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }
}
