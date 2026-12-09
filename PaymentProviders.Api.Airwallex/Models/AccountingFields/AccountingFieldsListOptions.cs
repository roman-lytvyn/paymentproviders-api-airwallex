using System.Collections.Generic;
using PaymentProviders.Api.Airwallex.Transport;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Optional query parameters of <c>AccountingFields.ListAsync</c>.</summary>
public class AccountingFieldsListOptions
{
    /// <summary>A bookmark for use in pagination to retrieve the next or previous page of results.</summary>
    public string? Page { get; set; }

    /// <summary>The number of items returned per page, between 1 and 100. The default is 100.</summary>
    public long? PageSize { get; set; }

    /// <summary>Filter by accounting field status.</summary>
    /// <seealso cref="AccountingResourceStatus"/>
    public string? Status { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        AirwallexQuery.From(null)
            .Add("page", Page)
            .Add("page_size", PageSize)
            .Add("status", Status)
            .Values;
}
