namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Alias status.</summary>
public static class GlobalAccountAliasClientStatus
{
    public const string RequiresAction = "REQUIRES_ACTION";

    public const string Processing = "PROCESSING";

    public const string Active = "ACTIVE";

    public const string PortInitiated = "PORT_INITIATED";

    public const string Ported = "PORTED";

    public const string CancellationRequested = "CANCELLATION_REQUESTED";

    public const string Cancelled = "CANCELLED";

    public const string Failed = "FAILED";

    public const string SuspensionRequested = "SUSPENSION_REQUESTED";

    public const string Suspended = "SUSPENDED";
}
