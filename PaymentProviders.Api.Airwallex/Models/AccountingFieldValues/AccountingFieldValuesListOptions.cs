using System.Collections.Generic;
using PaymentProviders.Api.Airwallex.Transport;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Optional query parameters of <c>AccountingFieldValues.ListAsync</c>.</summary>
public class AccountingFieldValuesListOptions
{
    /// <summary>Filter by accounting field ID.</summary>
    public string? AccountingFieldId { get; set; }

    /// <summary>A bookmark for use in pagination to retrieve the next or previous page of results.</summary>
    public string? Page { get; set; }

    /// <summary>The number of items returned per page, between 1 and 100. The default is 100.</summary>
    public long? PageSize { get; set; }

    /// <summary>Filter by accounting field value status.</summary>
    /// <seealso cref="AccountingResourceStatus"/>
    public string? Status { get; set; }

    /// <summary>Filter by external ID.</summary>
    public string? ExternalId { get; set; }

    /// <summary>Filter by legal entity ID.</summary>
    public string? LegalEntityId { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        AirwallexQuery.From(null)
            .Add("accounting_field_id", AccountingFieldId)
            .Add("page", Page)
            .Add("page_size", PageSize)
            .Add("status", Status)
            .Add("external_id", ExternalId)
            .Add("legal_entity_id", LegalEntityId)
            .Values;
}
