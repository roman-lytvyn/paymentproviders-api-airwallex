namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Type of action to be taken.</summary>
public static class CoreResourcesNextActionType
{
    public const string VerifyMicroDeposits = "verify_micro_deposits";

    public const string ConfirmAccount = "confirm_account";

    public const string Auth = "auth";

    public const string UpdateMandate = "update_mandate";

    public const string ExternalAuthorize = "external_authorize";

    public const string ExternalUnsuspendMandate = "external_unsuspend_mandate";
}
