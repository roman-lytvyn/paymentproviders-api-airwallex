using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Remote provisioning config. You will need to reach out to our support team to enable this feature for you.</summary>
public class IssuingConfigUpdateRequestRemoteProvisioningConfig
{
    /// <summary>Default action when remote provisioning attempt fails.</summary>
    /// <seealso cref="IssuingConfigUpdateRequestRemoteProvisioningConfigDefaultAction"/>
    [JsonProperty("default_action")]
    public string? DefaultAction { get; set; }

    /// <summary>Remote Provisioning config enabled flag, Airwallex will start sending remote provisioning requests to your endpoint once this flag is enabled.</summary>
    [JsonProperty("enabled")]
    public bool? Enabled { get; set; }
}
