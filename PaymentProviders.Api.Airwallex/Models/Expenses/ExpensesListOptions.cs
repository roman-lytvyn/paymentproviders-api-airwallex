using System.Collections.Generic;
using PaymentProviders.Api.Airwallex.Transport;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Optional query parameters of <c>Expenses.ListAsync</c>.</summary>
public class ExpensesListOptions
{
    /// <summary>A bookmark for use in pagination to retrieve either the next page or the previous page of results. You can fetch the value for this identifier from the response of the previous API call.</summary>
    public string? Page { get; set; }

    /// <summary>The number of items returned per page, between 1 and 100. The default is 100.</summary>
    public long? PageSize { get; set; }

    /// <summary>Filter by expenses created after this timestamp (inclusive) in ISO8601 format. If not specified, defaults to last 30 days from <c>to_created_at</c>.</summary>
    public string? FromCreatedAt { get; set; }

    /// <summary>Filter by expenses created before this timestamp (exclusive) in ISO8601 format. If not specified, defaults to now.</summary>
    public string? ToCreatedAt { get; set; }

    /// <summary>Filter by expense statuses. Additional values may appear; implementations should handle unknown values gracefully.</summary>
    /// <seealso cref="ExpensesListStatus"/>
    public IEnumerable<string>? Status { get; set; }

    /// <summary>Filter by card transaction properties.</summary>
    public IDictionary<string, string>? CardTransaction { get; set; }

    /// <summary>Filter by card types. <c>COMPANY</c> identifies company cards and <c>EMPLOYEE</c> identifies employee cards.</summary>
    /// <seealso cref="ExpensesListCardType"/>
    public IEnumerable<string>? CardType { get; set; }

    /// <summary>Filter by sync statuses.</summary>
    /// <seealso cref="ExpensesListSyncStatus"/>
    public IEnumerable<string>? SyncStatus { get; set; }

    /// <summary>Filter by legal entity identifier.</summary>
    public string? LegalEntityId { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        AirwallexQuery.From(null)
            .Add("page", Page)
            .Add("page_size", PageSize)
            .Add("from_created_at", FromCreatedAt)
            .Add("to_created_at", ToCreatedAt)
            .AddEach("status", Status)
            .AddDeep("card_transaction", CardTransaction)
            .AddEach("card_type", CardType)
            .AddEach("sync_status", SyncStatus)
            .Add("legal_entity_id", LegalEntityId)
            .Values;
}
