namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Default action when remote provisioning attempt fails.</summary>
public static class IssuingConfigUpdateRequestRemoteProvisioningConfigDefaultAction
{
    public const string Unknown = "UNKNOWN";

    public const string ConditionalApproval = "CONDITIONAL_APPROVAL";

    public const string GenericDecline = "GENERIC_DECLINE";
}
