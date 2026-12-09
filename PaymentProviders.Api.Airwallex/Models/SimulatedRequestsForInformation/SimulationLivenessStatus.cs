namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>The status of the liveness verification.</summary>
public static class SimulationLivenessStatus
{
    public const string Failed = "FAILED";

    public const string NotStarted = "NOT_STARTED";

    public const string Started = "STARTED";

    public const string Submitted = "SUBMITTED";

    public const string Succeeded = "SUCCEEDED";
}
