using System.Collections.Generic;
using PaymentProviders.Api.Airwallex.Transport;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Optional query parameters of <c>CardTransactions.ListAsync</c>.</summary>
public class CardTransactionsListOptions
{
    /// <summary>Filter by billing currency (3-letter ISO 4217 code).</summary>
    public string? BillingCurrency { get; set; }

    /// <summary>Filter by card. Only returns card transactions associated with this card.</summary>
    public string? CardId { get; set; }

    /// <summary>Filter for items created after this date in ISO8601 format (inclusive).</summary>
    public string? FromCreatedAt { get; set; }

    /// <summary>Filter by lifecycle. Only returns card transactions belonging to this lifecycle.</summary>
    public string? LifecycleId { get; set; }

    /// <summary>A bookmark for use in pagination to retrieve either the next page or the previous page of results. You can fetch the value for this identifier from the response of the previous API call. To retrieve the next page of results, pass the value of <c>page_after</c> (if not null) from the response to a subsequent call. To retrieve the previous page of results, pass the value of <c>page_before</c> (if not null) from the response to a subsequent call.</summary>
    public string? Page { get; set; }

    /// <summary>Number of related objects to be listed per page. The maximum is 100.</summary>
    public long? PageSize { get; set; }

    /// <summary>Filter by status. One of <c>AUTHORIZED</c>, <c>CLEARED</c>, <c>DECLINED</c>, <c>EXPIRED</c>, <c>REVERSED</c>, or <c>VERIFIED</c>.</summary>
    /// <seealso cref="CardTransactionsListStatus"/>
    public string? Status { get; set; }

    /// <summary>Filter for items created before this date in ISO8601 format (inclusive).</summary>
    public string? ToCreatedAt { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        AirwallexQuery.From(null)
            .Add("billing_currency", BillingCurrency)
            .Add("card_id", CardId)
            .Add("from_created_at", FromCreatedAt)
            .Add("lifecycle_id", LifecycleId)
            .Add("page", Page)
            .Add("page_size", PageSize)
            .Add("status", Status)
            .Add("to_created_at", ToCreatedAt)
            .Values;
}
