using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class IssuingConfigUpdateRequest
{
    /// <summary>Whether auto currency conversion is enabled.</summary>
    [JsonProperty("enable_auto_conversion")]
    public bool? EnableAutoConversion { get; set; }

    /// <summary>The designated primary currency used as the funding source for auto currency conversion.</summary>
    /// <seealso cref="AirwallexCurrencies"/>
    [JsonProperty("primary_currency")]
    public string? PrimaryCurrency { get; set; }

    /// <summary>Remote authorization config. Please read the remote auth product documentation for more information. You will need to reach out to our support team to enable this feature for you.</summary>
    [JsonProperty("remote_auth")]
    public IssuingConfigUpdateRequestRemoteAuth? RemoteAuth { get; set; }

    /// <summary>Remote call config. You will need to reach out to our support team to enable this feature for you.</summary>
    [JsonProperty("remote_call_config")]
    public IssuingConfigUpdateRequestRemoteCallConfig? RemoteCallConfig { get; set; }

    /// <summary>Remote provisioning config. You will need to reach out to our support team to enable this feature for you.</summary>
    [JsonProperty("remote_provisioning_config")]
    public IssuingConfigUpdateRequestRemoteProvisioningConfig? RemoteProvisioningConfig { get; set; }
}
