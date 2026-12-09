using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Remote call config. You will need to reach out to our support team to enable this feature for you.</summary>
public class IssuingConfigUpdateRequestRemoteCallConfig
{
    /// <summary>Individual remote call method configs.</summary>
    [JsonProperty("methods")]
    public List<IssuingConfigUpdateRequestRemoteCallConfigMethodsItem>? Methods { get; set; }

    /// <summary>Shared secret to verify remote call requests. Please note this field only return once when you init remote call config or request a new secret in the update request, get issuing setting always return null.</summary>
    [JsonProperty("shared_secret")]
    public string? SharedSecret { get; set; }

    /// <summary>The base url for remote calls, which will be combined with the path supplied for individual methods.</summary>
    [JsonProperty("url")]
    public string? Url { get; set; }
}
