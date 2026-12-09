namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>The operation to perform on the token.</summary>
public static class DigitalWalletTokensLifecycleRequestOperationType
{
    /// <summary>Permanently deactivate the token. Its status becomes <c>DEACTIVATED</c>. This cannot be undone, and the card must be provisioned again to create a new token.</summary>
    public const string Delete = "DELETE";

    /// <summary>Temporarily block the token. Its status becomes <c>SUSPENDED</c> and the token cannot be used until it is resumed.</summary>
    public const string Suspend = "SUSPEND";

    /// <summary>Reactivate a suspended token. Its status returns to <c>ACTIVE</c>.</summary>
    public const string Resume = "RESUME";

    /// <summary>Activate a token after the cardholder's identity has been verified by the Airwallex call center. Its status becomes <c>ACTIVE</c>. This operation requires <c>activation_code</c>.</summary>
    public const string CallCenterActivation = "CALL_CENTER_ACTIVATION";
}
