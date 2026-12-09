using System.Collections.Generic;
using PaymentProviders.Api.Airwallex.Transport;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Optional query parameters of <c>ActivityLog.ListSecurityAuditAsync</c>.</summary>
public class ActivityLogListSecurityAuditOptions
{
    /// <summary>The end date the audit log event time in ISO8601 format (exclusive), if not provided, default to from_event_time plus 180 days.</summary>
    public string? EndEventTime { get; set; }

    /// <summary>The start date of the audit log event time in ISO8601 format (inclusive), default and earliest value 2024-02-06T00:00:00+0800.</summary>
    public string? FromEventTime { get; set; }

    /// <summary>Page bookmark.</summary>
    public string? Page { get; set; }

    /// <summary>Page size, default 100 if not provided, valid value 1-2000.</summary>
    public long? PageSize { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        AirwallexQuery.From(null)
            .Add("end_event_time", EndEventTime)
            .Add("from_event_time", FromEventTime)
            .Add("page", Page)
            .Add("page_size", PageSize)
            .Values;
}
