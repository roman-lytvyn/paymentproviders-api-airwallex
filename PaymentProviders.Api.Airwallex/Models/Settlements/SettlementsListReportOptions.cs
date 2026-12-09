using System.Collections.Generic;
using PaymentProviders.Api.Airwallex.Transport;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Optional query parameters of <c>Settlements.ListReportAsync</c>.</summary>
public class SettlementsListReportOptions
{
    /// <summary>File format of the requested report. Supported formats are <c>csv</c> and <c>excel</c>. Default format is <c>excel</c>.</summary>
    public string? FileFormat { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        AirwallexQuery.From(null)
            .Add("file_format", FileFormat)
            .Values;
}
