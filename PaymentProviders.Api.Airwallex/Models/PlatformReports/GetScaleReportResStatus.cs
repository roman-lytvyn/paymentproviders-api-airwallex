namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Status of the report availability for download.</summary>
public static class GetScaleReportResStatus
{
    public const string Pending = "PENDING";

    public const string Completed = "COMPLETED";

    public const string Failed = "FAILED";
}
