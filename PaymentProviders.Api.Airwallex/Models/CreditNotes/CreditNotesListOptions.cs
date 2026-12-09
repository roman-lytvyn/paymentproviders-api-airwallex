using System.Collections.Generic;
using PaymentProviders.Api.Airwallex.Transport;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Optional query parameters of <c>CreditNotes.ListAsync</c>.</summary>
public class CreditNotesListOptions
{
    /// <summary>ID of the invoice.</summary>
    public string? InvoiceId { get; set; }

    /// <summary>ID of the billing customer.</summary>
    public string? BillingCustomerId { get; set; }

    /// <summary>The type of the credit note, one of: <c>BEFORE_PAYMENT</c>, <c>AFTER_PAYMENT</c>.</summary>
    public string? Type { get; set; }

    /// <summary>Status of the credit note, one of <c>DRAFT</c>, <c>FINALIZED</c>, and <c>VOIDED</c>.</summary>
    public string? Status { get; set; }

    /// <summary>The start date of created_at in ISO8601 format (inclusive).</summary>
    public string? FromCreatedAt { get; set; }

    /// <summary>The end date of created_at in ISO8601 format (exclusive).</summary>
    public string? ToCreatedAt { get; set; }

    /// <summary>A bookmark for use in pagination to retrieve either the next page or the previous page of results. You can fetch the value for this identifier from the response of the previous API call. To retrieve the next page of results, pass the value of <c>page_after</c> (if not <c>null</c>) from the response to a subsequent call. To retrieve the previous page of results, pass the value of <c>page_before</c> (if not <c>null</c>) from the response to a subsequent call.</summary>
    public string? Page { get; set; }

    /// <summary>Number of Credit Notes to be listed per page. Defaults to 20.</summary>
    public long? PageSize { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        AirwallexQuery.From(null)
            .Add("invoice_id", InvoiceId)
            .Add("billing_customer_id", BillingCustomerId)
            .Add("type", Type)
            .Add("status", Status)
            .Add("from_created_at", FromCreatedAt)
            .Add("to_created_at", ToCreatedAt)
            .Add("page", Page)
            .Add("page_size", PageSize)
            .Values;
}
