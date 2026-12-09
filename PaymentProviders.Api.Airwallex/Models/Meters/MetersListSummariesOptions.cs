using System.Collections.Generic;
using PaymentProviders.Api.Airwallex.Transport;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Optional query parameters of <c>Meters.ListSummariesAsync</c>.</summary>
public class MetersListSummariesOptions
{
    /// <summary>The time window to group the usage summary by. If not specified, a single summary for the entire time range is returned. When specified, the response will contain a list of summaries, one for each time window in the range. Possible values are <c>HOUR</c> or <c>DAY</c>. For <c>HOUR</c> grouping, <c>from_happened_at</c> and <c>to_happened_at</c> must align with hour boundaries (e.g., 2025-03-15T14:00:00+0000). For <c>DAY</c> grouping, <c>from_happened_at</c> and <c>to_happened_at</c> must align with UTC day boundaries (e.g., 2025-03-15T00:00:00+0000). If not specified, <c>from_happened_at</c> and <c>to_happened_at</c> must align with minute boundaries e.g., 2025-03-15T14:01:00+0000). The duration must not exceed one year.</summary>
    public string? GroupedBy { get; set; }

    /// <summary>The event property keys to break the usage summary down by. Each key must be one of the Meter's <c>dimension_keys</c>. If not specified, usage is not broken down by event property keys. Can be combined with <c>grouped_by</c> to break down each time window further — the response then contains one summary per (time window × dimension key combination).</summary>
    public IEnumerable<string>? GroupedByDimensions { get; set; }

    /// <summary>Filters the usage events included in the summary calculation by event property keys. Each key must be one of the Meter's <c>dimension_keys</c>.</summary>
    public IDictionary<string, string>? DimensionFilters { get; set; }

    /// <summary>A bookmark for use in pagination to retrieve either the next page or the previous page of results. You can fetch the value for this identifier from the response of the previous API call. To retrieve the next page of results, pass the value of <c>page_after</c> (if not <c>null</c>) from the response to a subsequent call. To retrieve the previous page of results, pass the value of <c>page_before</c> (if not <c>null</c>) from the response to a subsequent call.</summary>
    public string? Page { get; set; }

    /// <summary>Number of summaries per page. Defaults to 20.</summary>
    public long? PageSize { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        AirwallexQuery.From(null)
            .Add("grouped_by", GroupedBy)
            .AddEach("grouped_by_dimensions", GroupedByDimensions)
            .AddDeep("dimension_filters", DimensionFilters)
            .Add("page", Page)
            .Add("page_size", PageSize)
            .Values;
}
