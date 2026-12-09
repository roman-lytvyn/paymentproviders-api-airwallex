using System.Collections.Generic;
using PaymentProviders.Api.Airwallex.Transport;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Optional query parameters of <c>PurchaseOrders.ListAsync</c>.</summary>
public class PurchaseOrdersListOptions
{
    /// <summary>A bookmark for use in pagination to retrieve either the next page or the previous page of results. You can fetch the value for this identifier from the response of the previous API call.</summary>
    public string? Page { get; set; }

    /// <summary>The number of items returned per page, between 1 and 100. The default is 100.</summary>
    public long? PageSize { get; set; }

    /// <summary>Filter by purchase orders created after this timestamp (inclusive) in ISO8601 format. If not specified, defaults to last 30 days from <c>to_created_at</c>.</summary>
    public string? FromCreatedAt { get; set; }

    /// <summary>Filter by purchase orders created before this timestamp (exclusive) in ISO8601 format. If not specified, defaults to now.</summary>
    public string? ToCreatedAt { get; set; }

    /// <summary>Filter by purchase orders updated after this timestamp (inclusive) in ISO8601 format.</summary>
    public string? FromUpdatedAt { get; set; }

    /// <summary>Filter by purchase orders updated before this timestamp (exclusive) in ISO8601 format.</summary>
    public string? ToUpdatedAt { get; set; }

    /// <summary>Filter by purchase order status.</summary>
    /// <seealso cref="PurchaseOrdersListStatus"/>
    public string? Status { get; set; }

    /// <summary>Filter by sync status.</summary>
    /// <seealso cref="SyncStatus"/>
    public string? SyncStatus { get; set; }

    /// <summary>Filter by legal entity unique identifier.</summary>
    public string? LegalEntityId { get; set; }

    /// <summary>Filter by purchase order external unique identifier.</summary>
    public string? ExternalId { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        AirwallexQuery.From(null)
            .Add("page", Page)
            .Add("page_size", PageSize)
            .Add("from_created_at", FromCreatedAt)
            .Add("to_created_at", ToCreatedAt)
            .Add("from_updated_at", FromUpdatedAt)
            .Add("to_updated_at", ToUpdatedAt)
            .Add("status", Status)
            .Add("sync_status", SyncStatus)
            .Add("legal_entity_id", LegalEntityId)
            .Add("external_id", ExternalId)
            .Values;
}
