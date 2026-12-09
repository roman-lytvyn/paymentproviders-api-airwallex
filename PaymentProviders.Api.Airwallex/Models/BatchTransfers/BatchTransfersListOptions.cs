using System.Collections.Generic;
using PaymentProviders.Api.Airwallex.Transport;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Optional query parameters of <c>BatchTransfers.ListAsync</c>.</summary>
public class BatchTransfersListOptions
{
    /// <summary>A bookmark for use in pagination to retrieve either the next page or the previous page of results. You can fetch the value for this identifier from the response of the previous API call. To retrieve the next page of results, pass the value of page_after (if not null) from the response to a subsequent call. To retrieve the previous page of results, pass the value of page_before (if not null) from the response to a subsequent call.</summary>
    public string? Page { get; set; }

    /// <summary>Number of results per page, default and max value is 50.</summary>
    public long? PageSize { get; set; }

    /// <summary>Batch transfer <c>request_id</c>.</summary>
    public string? RequestId { get; set; }

    /// <summary>Batch transfer <c>short_reference_id</c>.</summary>
    public string? ShortReferenceId { get; set; }

    /// <summary>The batch transfer status.</summary>
    public string? Status { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        AirwallexQuery.From(null)
            .Add("page", Page)
            .Add("page_size", PageSize)
            .Add("request_id", RequestId)
            .Add("short_reference_id", ShortReferenceId)
            .Add("status", Status)
            .Values;
}
