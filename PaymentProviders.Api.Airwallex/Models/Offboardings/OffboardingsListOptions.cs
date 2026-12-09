using System.Collections.Generic;
using PaymentProviders.Api.Airwallex.Transport;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Optional query parameters of <c>Offboardings.ListAsync</c>.</summary>
public class OffboardingsListOptions
{
    /// <summary>The start date of created_at in ISO8601 format (inclusive).</summary>
    public string? FromCreatedAt { get; set; }

    /// <summary>A bookmark for use in pagination to retrieve the next or previous page of results.</summary>
    public string? Page { get; set; }

    /// <summary>Number of results per page. Default 100, min 10, max 200.</summary>
    public long? PageSize { get; set; }

    /// <summary>Status of offboarding request.</summary>
    /// <seealso cref="OffboardingsListStatus"/>
    public string? Status { get; set; }

    /// <summary>The end date of created_at in ISO8601 format (inclusive).</summary>
    public string? ToCreatedAt { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        AirwallexQuery.From(null)
            .Add("from_created_at", FromCreatedAt)
            .Add("page", Page)
            .Add("page_size", PageSize)
            .Add("status", Status)
            .Add("to_created_at", ToCreatedAt)
            .Values;
}
