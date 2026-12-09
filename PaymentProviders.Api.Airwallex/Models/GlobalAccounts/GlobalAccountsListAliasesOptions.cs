using System.Collections.Generic;
using PaymentProviders.Api.Airwallex.Transport;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Optional query parameters of <c>GlobalAccounts.ListAliasesAsync</c>.</summary>
public class GlobalAccountsListAliasesOptions
{
    /// <summary>The start time of <c>created_at</c> in ISO 8601 format (inclusive).</summary>
    public string? FromCreatedAt { get; set; }

    /// <summary>A bookmark for use in pagination to retrieve either the next page or the previous page of results. You can fetch the value for this identifier from the response of the previous API call. To retrieve the next page of results, pass the value of page_after (if not null) from the response to a subsequent call. To retrieve the previous page of results, pass the value of page_before (if not null) from the response to a subsequent call.</summary>
    public string? Page { get; set; }

    /// <summary>Number of results per page. Default value is 100, maximum value is 2000.</summary>
    public long? PageSize { get; set; }

    /// <summary>Status of the alias.</summary>
    public string? Status { get; set; }

    /// <summary>The end time of <c>created_at</c> in ISO 8601 format (inclusive).</summary>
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
