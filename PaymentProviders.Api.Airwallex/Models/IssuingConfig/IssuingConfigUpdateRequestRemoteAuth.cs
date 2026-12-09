using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Remote authorization config. Please read the remote auth product documentation for more information. You will need to reach out to our support team to enable this feature for you.</summary>
public class IssuingConfigUpdateRequestRemoteAuth
{
    /// <summary>Default action when remote auth failed - <c>AUTHORIZED</c> or <c>DECLINED</c>.</summary>
    [JsonProperty("default_action")]
    public string? DefaultAction { get; set; }

    /// <summary>Remote auth feature enabled flag.</summary>
    [JsonProperty("enabled")]
    public bool? Enabled { get; set; }

    /// <summary>Should create a new shared secret for remote auth.</summary>
    [JsonProperty("new_shared_secret")]
    public bool? NewSharedSecret { get; set; }

    /// <summary>The url for your remote auth endpoint, this is a mandatory field when you init your remote auth config.</summary>
    [JsonProperty("url")]
    public string? Url { get; set; }

    /// <summary>Specifies the remote auth payload version (1 or 2). Defaults to 2 on creation. If omitted during updates, the existing value is retained.</summary>
    [JsonProperty("version")]
    public long? Version { get; set; }
}
