using System.Collections.Generic;
using PaymentProviders.Api.Airwallex.Transport;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Optional query parameters of <c>BillingTransactions.ListAsync</c>.</summary>
public class BillingTransactionsListOptions
{
    /// <summary>ID of the Invoice this Billing Transaction is associated with. Exactly one of <c>invoice_id</c> or <c>credit_note_id</c> is required.</summary>
    public string? InvoiceId { get; set; }

    /// <summary>ID of the Credit Note this Billing Transaction is associated with. Exactly one of <c>invoice_id</c> or <c>credit_note_id</c> is required.</summary>
    public string? CreditNoteId { get; set; }

    /// <summary>The start date of <c>created_at</c> in ISO8601 format (inclusive).</summary>
    public string? FromCreatedAt { get; set; }

    /// <summary>The end date of <c>created_at</c> in ISO8601 format (exclusive).</summary>
    public string? ToCreatedAt { get; set; }

    /// <summary>A bookmark for use in pagination to retrieve either the next page or the previous page of results. You can fetch the value for this identifier from the response of the previous API call. To retrieve the next page of results, pass the value of <c>page_after</c> (if not <c>null</c>) from the response to a subsequent call. To retrieve the previous page of results, pass the value of <c>page_before</c> (if not <c>null</c>) from the response to a subsequent call.</summary>
    public string? Page { get; set; }

    /// <summary>Number of Billing Transactions per page. Defaults to <c>20</c>.</summary>
    public long? PageSize { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        AirwallexQuery.From(null)
            .Add("invoice_id", InvoiceId)
            .Add("credit_note_id", CreditNoteId)
            .Add("from_created_at", FromCreatedAt)
            .Add("to_created_at", ToCreatedAt)
            .Add("page", Page)
            .Add("page_size", PageSize)
            .Values;
}
