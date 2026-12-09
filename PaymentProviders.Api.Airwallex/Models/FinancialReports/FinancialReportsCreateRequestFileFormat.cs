namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>File format of financial report to create.</summary>
public static class FinancialReportsCreateRequestFileFormat
{
    /// <summary>Supported formats for Balance Activity Reports, Settlement and Transaction Reconciliation Reports</summary>
    public const string Csv = "CSV";

    /// <summary>Supported formats for Balance Activity Reports, Settlement and Transaction Reconciliation Reports, Online Payment Transaction Reports</summary>
    public const string Excel = "EXCEL";

    /// <summary>Supported formats for Balance Activity Reports, Account Statement Reports</summary>
    public const string Pdf = "PDF";
}
