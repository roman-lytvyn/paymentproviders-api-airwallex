namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>The status of the liveness verification.</summary>
public static class LivenessStatus
{
    public const string NotStarted = "NOT_STARTED";

    public const string Started = "STARTED";

    public const string Submitted = "SUBMITTED";

    public const string Succeeded = "SUCCEEDED";

    public const string Failed = "FAILED";
}
