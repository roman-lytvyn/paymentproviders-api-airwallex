using System.Collections.Generic;
using PaymentProviders.Api.Airwallex.Transport;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Optional query parameters of <c>FinancialTransactions.ListAsync</c>.</summary>
public class FinancialTransactionsListOptions
{
    /// <summary>Batch unique identifier of the financial transaction.</summary>
    public string? BatchId { get; set; }

    /// <summary>The currency (3-letter ISO-4217 code) of the financial transaction.</summary>
    public string? Currency { get; set; }

    /// <summary>The start time of <c>created_at</c> in ISO8601 format (inclusive).</summary>
    public string? FromCreatedAt { get; set; }

    /// <summary>Page number, default is 0, max is 2000.</summary>
    public long? PageNum { get; set; }

    /// <summary>Number of results per page, default is 100, max is 1000.</summary>
    public long? PageSize { get; set; }

    /// <summary>The source unique identifier of the transaction.</summary>
    public string? SourceId { get; set; }

    /// <summary>Status of the financial transaction, one of: <c>PENDING</c>, <c>SETTLED</c>.</summary>
    public string? Status { get; set; }

    /// <summary>The end time of <c>created_at</c> in ISO8601 format (inclusive).</summary>
    public string? ToCreatedAt { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        AirwallexQuery.From(null)
            .Add("batch_id", BatchId)
            .Add("currency", Currency)
            .Add("from_created_at", FromCreatedAt)
            .Add("page_num", PageNum)
            .Add("page_size", PageSize)
            .Add("source_id", SourceId)
            .Add("status", Status)
            .Add("to_created_at", ToCreatedAt)
            .Values;
}
