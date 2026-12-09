namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Status of the report.</summary>
public static class PaymentAcceptanceFinancialSettlementReportReportStatus
{
    /// <summary><c>READY</c> once available for download</summary>
    public const string Ready = "READY";

    /// <summary><c>IN_PROGRESS</c> while still being generated</summary>
    public const string InProgress = "IN_PROGRESS";
}
