using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Required information to verify a Linked Account with EGIRO authentication, which could be parsed from the EGIRO redirect url.</summary>
public class LinkedAccountsCreateRequestEgiro
{
    /// <summary>The value is returned in the redirect url.</summary>
    [JsonProperty("auth_id")]
    public long? AuthId { get; set; }

    /// <summary>The value is returned in the redirect url.</summary>
    [JsonProperty("auth_reference")]
    public string? AuthReference { get; set; }
}
