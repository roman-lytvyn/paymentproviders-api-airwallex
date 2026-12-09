using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Remote authorization config. Please read the remote auth product documentation for more information. You will need to reach out to our support team to enable this feature for you.</summary>
public class NonPciRemoteAuthConfig
{
    /// <summary>Remote auth config creation time.</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>Default action when remote auth failed.</summary>
    /// <seealso cref="NonPciRemoteAuthConfigDefaultAction"/>
    [JsonProperty("default_action")]
    public string? DefaultAction { get; set; }

    /// <summary>Remote auth config enabled flag, Airwallex will start sending remote auth request to your endpoint once this flag is enabled.</summary>
    [JsonProperty("enabled")]
    public bool? Enabled { get; set; }

    /// <summary>Shared secret to verify our remote auth request. Please note this field only return once when you init remote auth config or request a new secret in the update request, get issuing setting always return null.</summary>
    [JsonProperty("shared_secret")]
    public string? SharedSecret { get; set; }

    /// <summary>Remote auth config last update time.</summary>
    [JsonProperty("updated_at")]
    public string? UpdatedAt { get; set; }

    /// <summary>The url for your remote auth endpoint, we will send remote auth request to this endpoint when your config is enabled.</summary>
    [JsonProperty("url")]
    public string? Url { get; set; }

    /// <summary>Specifies the remote auth payload version (1 or 2).</summary>
    [JsonProperty("version")]
    public long? Version { get; set; }
}
