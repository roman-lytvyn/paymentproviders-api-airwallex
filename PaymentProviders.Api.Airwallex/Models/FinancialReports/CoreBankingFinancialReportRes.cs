using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class CoreBankingFinancialReportRes
{
    /// <summary>File format of the report. One of <c>CSV</c>, <c>PDF</c>, <c>EXCEL</c>.</summary>
    [JsonProperty("file_format")]
    public string? FileFormat { get; set; }

    /// <summary>File name.</summary>
    [JsonProperty("file_name")]
    public string? FileName { get; set; }

    /// <summary>Unique identifier of the financial report.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>Contents expiration date. Will be empty string if report is in <c>PENDING</c> state or the report does not expire.</summary>
    [JsonProperty("report_expires_at")]
    public string? ReportExpiresAt { get; set; }

    /// <summary>Parameters used to generate report.</summary>
    [JsonProperty("report_parameters")]
    public CoreBankingFinancialReportParameters? ReportParameters { get; set; }

    /// <summary>Version of the report.</summary>
    [JsonProperty("report_version")]
    public string? ReportVersion { get; set; }

    /// <summary>Status of the report.</summary>
    /// <seealso cref="CoreBankingFinancialReportResStatus"/>
    [JsonProperty("status")]
    public string? Status { get; set; }

    /// <seealso cref="CoreBankingFinancialReportResType"/>
    [JsonProperty("type")]
    public string? Type { get; set; }
}
