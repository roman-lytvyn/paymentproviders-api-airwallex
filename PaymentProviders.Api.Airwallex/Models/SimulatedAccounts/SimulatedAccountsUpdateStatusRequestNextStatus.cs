namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>The connected account status to transition to.</summary>
public static class SimulatedAccountsUpdateStatusRequestNextStatus
{
    public const string ActionRequired = "ACTION_REQUIRED";

    public const string Active = "ACTIVE";

    public const string Suspended = "SUSPENDED";
}
