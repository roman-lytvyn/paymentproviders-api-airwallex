using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Required information to proceed with Truelayer authentication.</summary>
public class TruelayerAuth
{
    /// <summary>The Truelayer Auth Link to authorize.</summary>
    [JsonProperty("auth_url")]
    public string? AuthUrl { get; set; }
}
