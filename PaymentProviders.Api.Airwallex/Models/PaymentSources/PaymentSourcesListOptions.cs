using System.Collections.Generic;
using PaymentProviders.Api.Airwallex.Transport;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Optional query parameters of <c>PaymentSources.ListAsync</c>.</summary>
public class PaymentSourcesListOptions
{
    /// <summary>ID of the Billing Customer that the Payment Source belongs to.</summary>
    public string? BillingCustomerId { get; set; }

    /// <summary>ID of the linked payment account that this Payment Source is created with. You can find this in the "Account ID" section under Account Details in the Settings on the Airwallex Webapp.</summary>
    public string? LinkedPaymentAccountId { get; set; }

    /// <summary>The corresponding Payment Source ID on the payment provider's side. For Airwallex, this is the Payment Method ID.</summary>
    public string? ExternalId { get; set; }

    /// <summary>The start time of created_at in ISO8601 format (inclusive).</summary>
    public string? FromCreatedAt { get; set; }

    /// <summary>The end time of created_at in ISO8601 format (exclusive).</summary>
    public string? ToCreatedAt { get; set; }

    /// <summary>A bookmark for use in pagination to retrieve either the next page or the previous page of results. You can fetch the value for this identifier from the response of the previous API call. To retrieve the next page of results, pass the value of <c>page_after</c> (if not <c>null</c>) from the response to a subsequent call. To retrieve the previous page of results, pass the value of <c>page_before</c> (if not <c>null</c>) from the response to a subsequent call.</summary>
    public string? Page { get; set; }

    /// <summary>Number of Payment Sources to be listed per page. Defaults to <c>20</c>.</summary>
    public long? PageSize { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        AirwallexQuery.From(null)
            .Add("billing_customer_id", BillingCustomerId)
            .Add("linked_payment_account_id", LinkedPaymentAccountId)
            .Add("external_id", ExternalId)
            .Add("from_created_at", FromCreatedAt)
            .Add("to_created_at", ToCreatedAt)
            .Add("page", Page)
            .Add("page_size", PageSize)
            .Values;
}
