namespace PaymentProviders.Api.Airwallex.Models;

public static class AccountsListAccountStatus
{
    /// <summary>Additional information or action is required to continue.</summary>
    public const string ActionRequired = "ACTION_REQUIRED";

    /// <summary>Account is active.</summary>
    public const string Active = "ACTIVE";

    /// <summary>Account has been closed.</summary>
    public const string Closed = "CLOSED";

    /// <summary>Account has been created but not yet submitted.</summary>
    public const string Created = "CREATED";

    /// <summary>Account is inactive due to prolonged inactivity.</summary>
    public const string Dormant = "DORMANT";

    /// <summary>Account has been submitted for review.</summary>
    public const string Submitted = "SUBMITTED";

    /// <summary>Account is temporarily suspended.</summary>
    public const string Suspended = "SUSPENDED";
}
