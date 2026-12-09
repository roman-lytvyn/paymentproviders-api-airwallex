using System.Collections.Generic;
using PaymentProviders.Api.Airwallex.Transport;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Optional query parameters of <c>BillingCheckouts.ListAsync</c>.</summary>
public class BillingCheckoutsListOptions
{
    /// <summary>ID of the subscription for the Billing Checkout upon completion.</summary>
    public string? SubscriptionId { get; set; }

    /// <summary>The start date of <c>created_at</c> in ISO8601 format (inclusive).</summary>
    public string? FromCreatedAt { get; set; }

    /// <summary>The end date of <c>created_at</c> in ISO8601 format (exclusive).</summary>
    public string? ToCreatedAt { get; set; }

    /// <summary>Status of the Billing Checkout.</summary>
    public string? Status { get; set; }

    /// <summary>A bookmark for use in pagination to retrieve either the next page or the previous page of results. You can fetch the value for this identifier from the response of the previous API call. To retrieve the next page of results, pass the value of <c>page_after</c> (if not <c>null</c>) from the response to a subsequent call. To retrieve the previous page of results, pass the value of <c>page_before</c> (if not <c>null</c>) from the response to a subsequent call.</summary>
    public string? Page { get; set; }

    /// <summary>Number of Billing Checkouts per page. Defaults to <c>20</c>.</summary>
    public long? PageSize { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        AirwallexQuery.From(null)
            .Add("subscription_id", SubscriptionId)
            .Add("from_created_at", FromCreatedAt)
            .Add("to_created_at", ToCreatedAt)
            .Add("status", Status)
            .Add("page", Page)
            .Add("page_size", PageSize)
            .Values;
}
