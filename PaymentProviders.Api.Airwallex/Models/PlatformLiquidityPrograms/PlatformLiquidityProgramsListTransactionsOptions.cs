using System.Collections.Generic;
using PaymentProviders.Api.Airwallex.Transport;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Optional query parameters of <c>PlatformLiquidityPrograms.ListTransactionsAsync</c>.</summary>
public class PlatformLiquidityProgramsListTransactionsOptions
{
    /// <summary>Unique identifier of the Connected Account that the spending account is linked to.</summary>
    public string? ConnectedAccountId { get; set; }

    /// <summary>The transaction currency in 3-letter ISO-4217 format.</summary>
    public string? Currency { get; set; }

    /// <summary>The start date (inclusive) of the date range during which balance activity occurred in your program fund balance. If not specified, <c>from_post_at</c> defaults to 7 days before <c>to_post_at</c>.</summary>
    public string? FromPostAt { get; set; }

    /// <summary>Page marker to retrieve the previous or next page of results. Set this field to the value returned by <c>page_before</c> or <c>page_after</c> to retrieve the previous or next page, respectively.</summary>
    public string? Page { get; set; }

    /// <summary>Page size, range [10, 1000], default to 100.</summary>
    public long? PageSize { get; set; }

    /// <summary>The end date (exclusive) of the date range during which the balance activity occurred in your program fund balance. Defaults to today if neither this field nor <c>from_post_at</c> are specified. If <c>from_post_at</c> is specified, then <c>to_post_at</c> defaults to 7 days after the <c>from_post_at</c> date.</summary>
    public string? ToPostAt { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        AirwallexQuery.From(null)
            .Add("connected_account_id", ConnectedAccountId)
            .Add("currency", Currency)
            .Add("from_post_at", FromPostAt)
            .Add("page", Page)
            .Add("page_size", PageSize)
            .Add("to_post_at", ToPostAt)
            .Values;
}
