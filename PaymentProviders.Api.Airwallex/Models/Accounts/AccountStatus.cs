namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Status of the account. One of <c>CREATED</c>, <c>SUBMITTED</c>, <c>ACTION_REQUIRED</c>, <c>ACTIVE</c>, <c>SUSPENDED</c>, <c>DORMANT</c>, <c>CLOSED</c>. After a completed offboarding the account enters pending closure and is returned as <c>SUSPENDED</c> on all API versions; after a 30-day grace period it is permanently closed (<c>CLOSED</c> on this version, <c>SUSPENDED</c> on earlier versions). Additional values may be introduced over time; handle unknown values gracefully.</summary>
public static class AccountStatus
{
    /// <summary>Account has been created but not yet submitted.</summary>
    public const string Created = "CREATED";

    /// <summary>Account has been submitted for review.</summary>
    public const string Submitted = "SUBMITTED";

    /// <summary>Additional information or action is required to continue.</summary>
    public const string ActionRequired = "ACTION_REQUIRED";

    /// <summary>Account is active.</summary>
    public const string Active = "ACTIVE";

    /// <summary>Account is temporarily suspended.</summary>
    public const string Suspended = "SUSPENDED";

    /// <summary>Account is inactive due to prolonged inactivity.</summary>
    public const string Dormant = "DORMANT";

    /// <summary>Account has been closed.</summary>
    public const string Closed = "CLOSED";
}
