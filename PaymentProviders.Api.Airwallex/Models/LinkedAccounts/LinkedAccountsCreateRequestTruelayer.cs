using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Required information to verify a Linked Account with Truelayer authentication, which could be parsed from the Truelayer onSuccess callback url.</summary>
public class LinkedAccountsCreateRequestTruelayer
{
    /// <summary>The path parameter <c>code</c> retrieved from TrueLayer's callback url (redirect_url_host?code=code_value&amp;state=state_value).</summary>
    [JsonProperty("code")]
    public string? Code { get; set; }

    /// <summary>The path parameter <c>state</c> retrieved from TrueLayer's callback url (redirect_url_host?code=code_value&amp;state=state_value).</summary>
    [JsonProperty("state")]
    public long? State { get; set; }
}
