using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Browser specific data.</summary>
public class PaymentConsentsVerifyRequestDeviceDataBrowser
{
    /// <summary>Is Java enabled?</summary>
    [JsonProperty("java_enabled")]
    public bool? JavaEnabled { get; set; }

    /// <summary>Is JavaScript enabled?</summary>
    [JsonProperty("javascript_enabled")]
    public bool? JavascriptEnabled { get; set; }

    /// <summary>User Agent header value.</summary>
    [JsonProperty("user_agent")]
    public string? UserAgent { get; set; }
}
