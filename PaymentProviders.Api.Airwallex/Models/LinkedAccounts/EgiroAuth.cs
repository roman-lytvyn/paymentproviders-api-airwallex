using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Required information to proceed with EGIRO authentication.</summary>
public class EgiroAuth
{
    /// <summary>The EGIRO Auth Link to authorize.</summary>
    [JsonProperty("auth_url")]
    public string? AuthUrl { get; set; }
}
