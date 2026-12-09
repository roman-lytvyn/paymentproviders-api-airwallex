using System.Collections.Generic;
using PaymentProviders.Api.Airwallex.Transport;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Optional query parameters of <c>CardTransactionLifecycles.ListAsync</c>.</summary>
public class CardTransactionLifecyclesListOptions
{
    /// <summary>Filter by card. Only returns lifecycles associated with this card.</summary>
    public string? CardId { get; set; }

    /// <summary>Filter for items created after this date in ISO8601 format (inclusive).</summary>
    public string? FromCreatedAt { get; set; }

    /// <summary>A bookmark for use in pagination to retrieve either the next page or the previous page of results. You can fetch the value for this identifier from the response of the previous API call. To retrieve the next page of results, pass the value of <c>page_after</c> (if not null) from the response to a subsequent call. To retrieve the previous page of results, pass the value of <c>page_before</c> (if not null) from the response to a subsequent call.</summary>
    public string? Page { get; set; }

    /// <summary>Number of related objects to be listed per page. The maximum is 100.</summary>
    public long? PageSize { get; set; }

    /// <summary>Filter for items created before this date in ISO8601 format (inclusive).</summary>
    public string? ToCreatedAt { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        AirwallexQuery.From(null)
            .Add("card_id", CardId)
            .Add("from_created_at", FromCreatedAt)
            .Add("page", Page)
            .Add("page_size", PageSize)
            .Add("to_created_at", ToCreatedAt)
            .Values;
}
