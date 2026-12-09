namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>The status of the Linked Account.</summary>
public static class LinkedAccountStatus
{
    public const string RequiresAction = "REQUIRES_ACTION";

    public const string Processing = "PROCESSING";

    public const string Succeeded = "SUCCEEDED";

    public const string Failed = "FAILED";

    public const string Suspended = "SUSPENDED";
}
