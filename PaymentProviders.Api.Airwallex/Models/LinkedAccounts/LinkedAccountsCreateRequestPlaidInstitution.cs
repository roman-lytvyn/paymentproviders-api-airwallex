using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>The financial institution that was selected in the Plaid Modal.</summary>
public class LinkedAccountsCreateRequestPlaidInstitution
{
    /// <summary>The institution identifier assigned by Plaid.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>The full financial institution name.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }
}
