using System.Collections.Generic;
using PaymentProviders.Api.Airwallex.Transport;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Optional query parameters of <c>Reimbursements.ListReportsAsync</c>.</summary>
public class ReimbursementsListReportsOptions
{
    /// <summary>A bookmark for use in pagination to retrieve either the next page or the previous page of results. You can fetch the value for this identifier from the response of the previous API call.</summary>
    public string? Page { get; set; }

    /// <summary>The number of items returned per page, between 1 and 100. The default is 100.</summary>
    public long? PageSize { get; set; }

    /// <summary>Filter by reimbursement reports updated after this timestamp (inclusive) in ISO8601 format.</summary>
    public string? FromUpdatedAt { get; set; }

    /// <summary>Filter by reimbursement reports updated before this timestamp (exclusive) in ISO8601 format.</summary>
    public string? ToUpdatedAt { get; set; }

    /// <summary>Filter by reimbursement report statuses.</summary>
    /// <seealso cref="ReimbursementsListReportsStatus"/>
    public IEnumerable<string>? Status { get; set; }

    /// <summary>Filter by sync statuses.</summary>
    /// <seealso cref="SyncStatus"/>
    public IEnumerable<string>? SyncStatus { get; set; }

    /// <summary>Filter by legal entity unique identifier.</summary>
    public string? LegalEntityId { get; set; }

    /// <summary>Filter by approver user email.</summary>
    public string? Approver { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        AirwallexQuery.From(null)
            .Add("page", Page)
            .Add("page_size", PageSize)
            .Add("from_updated_at", FromUpdatedAt)
            .Add("to_updated_at", ToUpdatedAt)
            .AddEach("status", Status)
            .AddEach("sync_status", SyncStatus)
            .Add("legal_entity_id", LegalEntityId)
            .Add("approver", Approver)
            .Values;
}
