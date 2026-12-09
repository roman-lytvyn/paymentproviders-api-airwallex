using System.Collections.Generic;
using PaymentProviders.Api.Airwallex.Transport;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Optional query parameters of <c>Watchlist.ListAsync</c>.</summary>
public class WatchlistListOptions
{
    /// <summary>Filter on action of Watchlist item.</summary>
    public string? Action { get; set; }

    /// <summary>The start date of created_at in ISO8601 format (yyyy-MM-dd'T'HH:mm:ssZ). The default is 30 days before <c>to_create_at</c>.</summary>
    public string? FromCreatedAt { get; set; }

    /// <summary>A bookmark for use in pagination to retrieve either the next page or the previous page of results. You can fetch the value for this identifier from the response of the previous API call. To retrieve the next page of results, pass the value of page_after (if not null) from the response to a subsequent call. To retrieve the previous page of results, pass the value of page_before (if not null) from the response to a subsequent call.</summary>
    public string? Page { get; set; }

    /// <summary>A limit on the number of records to be returned on a page, between 1 and 2000. The default is 100.</summary>
    public long? PageSize { get; set; }

    /// <summary>Filter on status of Watchlist item.</summary>
    public string? Status { get; set; }

    /// <summary>The end date of created_at in ISO8601 format (yyyy-MM-dd'T'HH:mm:ssZ). The default is current time.</summary>
    public string? ToCreatedAt { get; set; }

    /// <summary>Filter on type of Watchlist item.</summary>
    public string? Type { get; set; }

    /// <summary>Filter on value of Watchlist item.</summary>
    public string? Value { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        AirwallexQuery.From(null)
            .Add("action", Action)
            .Add("from_created_at", FromCreatedAt)
            .Add("page", Page)
            .Add("page_size", PageSize)
            .Add("status", Status)
            .Add("to_created_at", ToCreatedAt)
            .Add("type", Type)
            .Add("value", Value)
            .Values;
}
