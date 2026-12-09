using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class LinkedAccountsRefreshRequest
{
    /// <summary>Required information to generate a EGIRO authentication.</summary>
    [JsonProperty("egiro")]
    public LinkedAccountsRefreshRequestEgiro? Egiro { get; set; }

    /// <summary>Required information to generate a Plaid authentication.</summary>
    [JsonProperty("plaid")]
    public LinkedAccountsRefreshRequestPlaid? Plaid { get; set; }

    /// <summary>Required information to generate a Truelayer authentication.</summary>
    [JsonProperty("truelayer")]
    public LinkedAccountsRefreshRequestTruelayer? Truelayer { get; set; }

    /// <summary>Specify a verification type for your external bank account.</summary>
    /// <seealso cref="LinkedAccountsRefreshRequestType"/>
    [JsonProperty("type")]
    public string? Type { get; set; }
}
