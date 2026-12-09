using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class NonPciIssuingSetting
{
    /// <summary>Transaction usage settings. The default controls are set based on regulatory requirements and can only be reviewed by reaching out to an Account Services team member.</summary>
    [JsonProperty("blocked_transaction_usages")]
    public List<NonPciTransactionUsage>? BlockedTransactionUsages { get; set; }

    /// <summary>Whether auto currency conversion is enabled.</summary>
    [JsonProperty("enable_auto_conversion")]
    public bool? EnableAutoConversion { get; set; }

    /// <summary>The designated primary currency used as the funding source for auto currency conversion.</summary>
    /// <seealso cref="AirwallexCurrencies"/>
    [JsonProperty("primary_currency")]
    public string? PrimaryCurrency { get; set; }

    /// <summary>Remote authorization config. Please read the remote auth product documentation for more information. You will need to reach out to our support team to enable this feature for you.</summary>
    [JsonProperty("remote_auth_settings")]
    public NonPciRemoteAuthConfig? RemoteAuthSettings { get; set; }

    /// <summary>Remote call config. You will need to reach out to our support team to enable this feature for you.</summary>
    [JsonProperty("remote_call_config")]
    public NonPciRemoteCallConfig? RemoteCallConfig { get; set; }

    /// <summary>Digital wallet remote provisioning config. You will need to reach out to our support team to enable this feature for you.</summary>
    [JsonProperty("remote_provisioning_config")]
    public NonPciRemoteProvisioningConfig? RemoteProvisioningConfig { get; set; }

    /// <summary>Spending limit settings. The default and maximum limits can be modified by reaching out to an Account Services team member.</summary>
    [JsonProperty("spending_limit_settings")]
    public NonPciSpendingLimitSettings? SpendingLimitSettings { get; set; }
}
