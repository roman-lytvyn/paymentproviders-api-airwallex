namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Reason for the report generation failing. Only returned if the status is <c>FAILED</c>.</summary>
public static class GetScaleReportResFailedReason
{
    public const string ReportSizeLimitExceeded = "REPORT_SIZE_LIMIT_EXCEEDED";

    public const string SystemFailure = "SYSTEM_FAILURE";
}
