using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class CustomerClientSecret
{
    /// <summary>Customer's client secret for browser or app. Only returned by Customer create API. The provided client_secret is valid for 60 minutes.</summary>
    [JsonProperty("client_secret")]
    public string? ClientSecret { get; set; }

    /// <summary>Time at when the client secret expires.</summary>
    [JsonProperty("expired_time")]
    public string? ExpiredTime { get; set; }
}
