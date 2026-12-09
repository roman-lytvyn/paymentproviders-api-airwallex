using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class LinkedAccountsAuthRequest
{
    /// <summary>Required information to generate a EGIRO authentication.</summary>
    [JsonProperty("egiro")]
    public LinkedAccountsAuthRequestEgiro? Egiro { get; set; }

    /// <summary>Required information to generate a Plaid authentication.</summary>
    [JsonProperty("plaid")]
    public LinkedAccountsAuthRequestPlaid? Plaid { get; set; }

    /// <summary>Required information to generate a Truelayer authentication.</summary>
    [JsonProperty("truelayer")]
    public LinkedAccountsAuthRequestTruelayer? Truelayer { get; set; }

    /// <summary>Specify a verification type for your external bank account.</summary>
    /// <seealso cref="LinkedAccountsAuthRequestType"/>
    [JsonProperty("type")]
    public string? Type { get; set; }
}
