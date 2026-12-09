using System.Collections.Generic;
using PaymentProviders.Api.Airwallex.Transport;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Optional query parameters of <c>Invoices.ListAsync</c>.</summary>
public class InvoicesListOptions
{
    /// <summary>ID of the Billing Customer who the invoice is addressed to.</summary>
    public string? BillingCustomerId { get; set; }

    /// <summary>ID of the Subscription which generated this invoice, if any.</summary>
    public string? SubscriptionId { get; set; }

    /// <summary>Status of the invoice. Once the invoice is created, it will be defaulted to <c>DRAFT</c>, and once the invoice is finalized, it will turn to <c>FINALIZED</c>. When an invoice is voided, it will become <c>VOIDED</c>.</summary>
    public string? Status { get; set; }

    /// <summary>Status of the payment for the invoice, one of <c>UNPAID</c> and <c>PAID</c>.</summary>
    public string? PaymentStatus { get; set; }

    /// <summary>The start date of <c>created_at</c> in ISO8601 format (inclusive).</summary>
    public string? FromCreatedAt { get; set; }

    /// <summary>The end date of <c>created_at</c> in ISO8601 format (exclusive).</summary>
    public string? ToCreatedAt { get; set; }

    /// <summary>A bookmark for use in pagination to retrieve either the next page or the previous page of results. You can fetch the value for this identifier from the response of the previous API call. To retrieve the next page of results, pass the value of <c>page_after</c> (if not <c>null</c>) from the response to a subsequent call. To retrieve the previous page of results, pass the value of <c>page_before</c> (if not <c>null</c>) from the response to a subsequent call.</summary>
    public string? Page { get; set; }

    /// <summary>Number of Invoices per page. Defaults to <c>20</c>.</summary>
    public long? PageSize { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        AirwallexQuery.From(null)
            .Add("billing_customer_id", BillingCustomerId)
            .Add("subscription_id", SubscriptionId)
            .Add("status", Status)
            .Add("payment_status", PaymentStatus)
            .Add("from_created_at", FromCreatedAt)
            .Add("to_created_at", ToCreatedAt)
            .Add("page", Page)
            .Add("page_size", PageSize)
            .Values;
}
