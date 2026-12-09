namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Offboarding status.</summary>
public static class SimulationSandboxOnlyOffboardingStatus
{
    /// <summary>The offboarding request has been received and is currently being processed.</summary>
    public const string Pending = "PENDING";

    /// <summary>The offboarding request is complete and the account has been closed.</summary>
    public const string Completed = "COMPLETED";

    /// <summary>The offboarding request has been cancelled.</summary>
    public const string Cancelled = "CANCELLED";
}
