using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class LinkedAccountsCompleteAuthRequest
{
    /// <summary>The path parameter <c>auth_id</c> retrieved from EGIRO's callback url (redirect_url_host?auth_id=value1&amp;auth_reference=value2).</summary>
    [JsonProperty("auth_id")]
    public string? AuthId { get; set; }

    /// <summary>The path parameter <c>auth_reference</c> retrieved from EGIRO's callback url (redirect_url_host?auth_id=value1&amp;auth_reference=value2).</summary>
    [JsonProperty("auth_reference")]
    public string? AuthReference { get; set; }

    /// <summary>The path parameter <c>code</c> retrieved from TrueLayer's callback url (redirect_url_host?code=code_value&amp;state=state_value).</summary>
    [JsonProperty("code")]
    public string? Code { get; set; }

    /// <summary>The path parameter <c>state</c> retrieved from TrueLayer's callback url (redirect_url_host?code=code_value&amp;state=state_value).</summary>
    [JsonProperty("state")]
    public long? State { get; set; }

    /// <summary>The verification type that was used for your Linked Account.</summary>
    /// <seealso cref="LinkedAccountsCompleteAuthRequestType"/>
    [JsonProperty("type")]
    public string? Type { get; set; }
}
