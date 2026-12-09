using System.Collections.Generic;
using PaymentProviders.Api.Airwallex.Transport;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Optional query parameters of <c>Meters.ListAsync</c>.</summary>
public class MetersListOptions
{
    /// <summary>The meter's archived status, either <c>true</c> or <c>false</c>.</summary>
    public bool? Archived { get; set; }

    /// <summary>The name of the Usage Event to record for. Corresponds with the <c>event_name</c> field on Usage Events.</summary>
    public string? EventName { get; set; }

    /// <summary>Type of aggregation to perform.</summary>
    public string? AggregationMethod { get; set; }

    /// <summary>Property within the event to aggregate.</summary>
    public string? AggregationProperty { get; set; }

    /// <summary>The start time of <c>created_at</c> in ISO8601 format (inclusive).</summary>
    public string? FromCreatedAt { get; set; }

    /// <summary>The end time of <c>created_at</c> in ISO8601 format (exclusive).</summary>
    public string? ToCreatedAt { get; set; }

    /// <summary>A bookmark for use in pagination to retrieve either the next page or the previous page of results. You can fetch the value for this identifier from the response of the previous API call. To retrieve the next page of results, pass the value of <c>page_after</c> (if not <c>null</c>) from the response to a subsequent call. To retrieve the previous page of results, pass the value of <c>page_before</c> (if not <c>null</c>) from the response to a subsequent call.</summary>
    public string? Page { get; set; }

    /// <summary>Number of results per page. Defaults to 20.</summary>
    public long? PageSize { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        AirwallexQuery.From(null)
            .Add("archived", Archived)
            .Add("event_name", EventName)
            .Add("aggregation_method", AggregationMethod)
            .Add("aggregation_property", AggregationProperty)
            .Add("from_created_at", FromCreatedAt)
            .Add("to_created_at", ToCreatedAt)
            .Add("page", Page)
            .Add("page_size", PageSize)
            .Values;
}
