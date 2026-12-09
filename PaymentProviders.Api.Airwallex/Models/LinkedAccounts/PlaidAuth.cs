using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Required information to proceed with Plaid authentication.</summary>
public class PlaidAuth
{
    /// <summary>The expiration time of the Link Token in ISO8601 format.</summary>
    [JsonProperty("expires_at")]
    public string? ExpiresAt { get; set; }

    /// <summary>The Plaid Link Token to open a Plaid Modal.</summary>
    [JsonProperty("link_token")]
    public string? LinkToken { get; set; }
}
