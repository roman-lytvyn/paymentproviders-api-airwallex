using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class PaymentAcceptanceFinancialSettlementReport
{
    /// <summary>The date and time this settlement report was created.</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>ID of the settlement.</summary>
    [JsonProperty("settlement_id")]
    public string? SettlementId { get; set; }

    /// <summary>The url of the report. Available when <c>report_status</c> is <c>READY</c>, otherwise <c>null</c>.</summary>
    [JsonProperty("report_url")]
    public string? ReportUrl { get; set; }

    /// <summary>Status of the report.</summary>
    /// <seealso cref="PaymentAcceptanceFinancialSettlementReportReportStatus"/>
    [JsonProperty("report_status")]
    public string? ReportStatus { get; set; }
}
