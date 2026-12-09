using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class FinancialReportsCreateRequest
{
    /// <summary>List of additional fields to include as extra columns in the report, identified by field code. Additional fields add business-context columns to each report row to support reconciliation, as in the web app. Supported only for <c>TRANSACTION_RECON_REPORT</c> and <c>BALANCE_ACTIVITY_REPORT</c>; available field codes depend on the report type. Any field code that is invalid for the requested report type is rejected with an <c>invalid_argument</c> error, including codes supplied for a report type that does not support additional fields. See Additional fields in financial reports for the list of supported field codes.</summary>
    [JsonProperty("additional_fields")]
    public List<string>? AdditionalFields { get; set; }

    /// <summary>Currencies to be included in the report. Required for <c>ACCOUNT_STATEMENT_REPORT</c> and supported as an optional filter for <c>BALANCE_ACTIVITY_REPORT</c> and <c>SETTLEMENT_REPORT</c>. Other report types do not support this filter.</summary>
    [JsonProperty("currencies")]
    public List<string>? Currencies { get; set; }

    /// <summary>File format of financial report to create.</summary>
    /// <seealso cref="FinancialReportsCreateRequestFileFormat"/>
    [JsonProperty("file_format")]
    public string? FileFormat { get; set; }

    /// <summary>File name of the report. If left empty, a file name will be automatic generated following <c>{REPORT_TYPE}_{DATE}</c>.</summary>
    [JsonProperty("file_name")]
    public string? FileName { get; set; }

    /// <summary>Start date of the report (inclusive).</summary>
    [JsonProperty("from_date")]
    public string? FromDate { get; set; }

    /// <summary>Additional options for configuring report generation behavior.</summary>
    [JsonProperty("report_options")]
    public FinancialReportsCreateRequestReportOptions? ReportOptions { get; set; }

    /// <summary>Version of the report (Not applicable to <c>SETTLEMENT_REPORT</c>). If left empty, defaults to 1.1.0 for the <c>BALANCE_ACTIVITY_REPORT</c> and <c>TRANSACTION_RECON_REPORT</c>, and to 1.0.0 for other report types. See the Financial Report Product Docs for details on available report versions and the contents of each version.</summary>
    [JsonProperty("report_version")]
    public string? ReportVersion { get; set; }

    /// <summary>Settlement currencies to be included in the report. The report will include all settlement currencies if left empty. This filter is only supported by <c>TRANSACTION_RECON_REPORT</c>.</summary>
    [JsonProperty("settlement_currencies")]
    public List<string>? SettlementCurrencies { get; set; }

    /// <summary>Transaction statuses to be included in the report. The report will include all statuses if left empty. This filter is only supported by <c>TRANSACTION_RECON_REPORT</c>.</summary>
    [JsonProperty("statuses")]
    public List<string>? Statuses { get; set; }

    /// <summary>Timezone of the user requesting the report (Not applicable to <c>SETTLEMENT_REPORT</c>).</summary>
    [JsonProperty("time_zone")]
    public string? TimeZone { get; set; }

    /// <summary>End date of the report (inclusive).</summary>
    [JsonProperty("to_date")]
    public string? ToDate { get; set; }

    /// <summary>Transaction currencies to be included in the report. The report will include all transaction currencies if left empty. This filter is only supported by <c>TRANSACTION_RECON_REPORT</c>.</summary>
    [JsonProperty("transaction_currencies")]
    public List<string>? TransactionCurrencies { get; set; }

    /// <summary>Transaction types to be included in the report. Will include all transaction types if left empty. Supported Balance Activity Transaction Types: <c>ADJUSTMENT</c>, <c>CARD</c>, <c>CHARGE</c>, <c>CONVERSION</c>, <c>DEPOSIT</c>, <c>DIRECT_DEBIT</c>, <c>FEE</c>, <c>PAYIN</c>, <c>PAYOUT</c>, <c>TRANSFER</c>, <c>YIELD</c>. Supported Transaction Reconciliation Report Transaction Types: <c>ADJUSTMENT</c>, <c>CARD</c>, <c>CONVERSION</c>, <c>DEPOSIT</c>, <c>FEE</c>, <c>PAYMENT</c>, <c>PAYOUT</c>. Please leave blank when <c>type</c> is <c>ONLINE_PAYMENTS_TRANSACTION_REPORT</c> or <c>SETTLEMENT_REPORT</c>.</summary>
    [JsonProperty("transaction_types")]
    public List<string>? TransactionTypes { get; set; }

    /// <summary>Type of financial report to create.</summary>
    /// <seealso cref="FinancialReportsCreateRequestType"/>
    [JsonProperty("type")]
    public string? Type { get; set; }
}
