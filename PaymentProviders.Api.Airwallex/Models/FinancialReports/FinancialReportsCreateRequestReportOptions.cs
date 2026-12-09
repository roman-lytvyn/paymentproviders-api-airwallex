using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Additional options for configuring report generation behavior.</summary>
public class FinancialReportsCreateRequestReportOptions
{
    /// <summary>Whether to include reservation transactions in the report. Defaults to true if not specified. This parameter is only applicable to <c>BALANCE_ACTIVITY_REPORT</c> for versions v1.2 and onwards.</summary>
    [JsonProperty("include_reservations")]
    public bool? IncludeReservations { get; set; }
}
