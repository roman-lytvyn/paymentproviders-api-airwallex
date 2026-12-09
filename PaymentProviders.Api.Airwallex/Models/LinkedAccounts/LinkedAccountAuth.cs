using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class LinkedAccountAuth
{
    /// <summary>Required information to proceed with EGIRO authentication.</summary>
    [JsonProperty("egiro")]
    public EgiroAuth? Egiro { get; set; }

    /// <summary>Required information to proceed with Plaid authentication.</summary>
    [JsonProperty("plaid")]
    public PlaidAuth? Plaid { get; set; }

    /// <summary>Required information to proceed with Truelayer authentication.</summary>
    [JsonProperty("truelayer")]
    public TruelayerAuth? Truelayer { get; set; }

    /// <summary>The type of verification that has been generated.</summary>
    /// <seealso cref="LinkedAccountAuthType"/>
    [JsonProperty("type")]
    public string? Type { get; set; }
}
